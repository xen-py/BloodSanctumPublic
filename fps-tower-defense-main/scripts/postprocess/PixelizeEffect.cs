using Godot;
using System;

[Tool]
[GlobalClass]
public partial class PixelizeEffect : CompositorEffect
{
    const string TemplateShader = """
#version 450

// Invocations in the (x, y, z) dimension
layout(local_size_x = 8, local_size_y = 8, local_size_z = 1) in;

layout(rgba16f, set = 0, binding = 0) uniform image2D color_image;

// Our push constant
layout(push_constant, std430) uniform Params {
    vec2 raster_size;
    vec2 reserved;
} params;

// The code we want to execute in each invocation
void main() {
    ivec2 UV = ivec2(gl_GlobalInvocationID.xy);
    ivec2 VIEWPORT_SIZE = ivec2(params.raster_size);
    vec2 SCREEN_UV = vec2(UV) / vec2(VIEWPORT_SIZE);

    if (UV.x >= VIEWPORT_SIZE.x || UV.y >= VIEWPORT_SIZE.y) {
        return;
    }

    vec4 COLOR = imageLoad(color_image, UV);

    float brightness = 1.0;
    float resolution_downsampling = 2.0;

    vec2 ds_uv = vec2(UV) / resolution_downsampling;
    ivec2 rs_uv = ivec2(resolution_downsampling * ivec2(ds_uv));
    vec4 color = imageLoad(color_image, rs_uv);

    float vignette = smoothstep(0.75, 0.1, distance(SCREEN_UV, vec2(0.5))) * 1.0;

    COLOR = vec4(vec3(color.rgb * brightness) * vignette, 1.0);

    imageStore(color_image, UV, COLOR);
}
""";

    [Export(PropertyHint.MultilineText)] string ShaderCode {
        get { return _shaderCode; }
        set {
            _mutex.Lock();
            _shaderCode = value;
            _shaderIsDirty = true;
            _mutex.Unlock();
        }
    }
    private string _shaderCode = "";

    private RenderingDevice _rd;
    private Rid _shader;
    private Rid _pipeline;

    private Mutex _mutex = new Mutex();
    private bool _shaderIsDirty = true;

    public PixelizeEffect() {
        EffectCallbackType = CompositorEffect.EffectCallbackTypeEnum.PostTransparent;
        _rd = RenderingServer.GetRenderingDevice();
    }

    // System notifications, we want to react on the notification that
    // alerts us we are about to be destroyed.
    public override void _Notification(int notification) {
        if (notification == NotificationPredelete && _shader.IsValid) {
            _rd.FreeRid(_shader);
        }
    }

    private bool _CheckShader() {
        if (_rd == null) return false;

        string newShaderCode = "";

        _mutex.Lock();
        if (_shaderIsDirty) {
            newShaderCode = _shaderCode;
            _shaderIsDirty = false;
        }
        _mutex.Unlock();

        if (string.IsNullOrEmpty(newShaderCode)) {
            return _pipeline.IsValid;
        }

        newShaderCode = TemplateShader.Replace("#COMPUTE_CODE", newShaderCode);

        // Drop the old rendering server resources
        if (_shader.IsValid) {
            _rd.FreeRid(_shader);
            _shader = new Rid();
            _pipeline = new Rid();
        }

        // Load the new ones
        RDShaderSource shaderSource = new RDShaderSource();
        shaderSource.Language = RenderingDevice.ShaderLanguage.Glsl;
        shaderSource.SourceCompute = newShaderCode;
        RDShaderSpirV shaderSpirV = _rd.ShaderCompileSpirVFromSource(shaderSource);

        if (shaderSpirV.CompileErrorCompute != "") {
            GD.PushError(shaderSpirV.CompileErrorCompute);
            GD.PushError("In: " + newShaderCode);
            return false;
        }

        _shader = _rd.ShaderCreateFromSpirV(shaderSpirV);
        if (_shader.IsValid == false) {
            return false;
        }

        _pipeline = _rd.ComputePipelineCreate(_shader);
        return _pipeline.IsValid;
    }

    public override void _RenderCallback(int pEffectCallbackType, RenderData pRenderData) {
        if (_rd != null && pEffectCallbackType != 0 && _CheckShader()) {
            RenderSceneBuffersRD renderSceneBuffers = (RenderSceneBuffersRD) pRenderData.GetRenderSceneBuffers();
            if (renderSceneBuffers != null) {
                Vector2I size = renderSceneBuffers.GetInternalSize();
                if (size.X == 0 || size.Y == 0) {
                    return;
                }

                uint xGroups = ((uint) size.X - 1) / 8 + 1;
                uint yGroups = ((uint) size.Y - 1) / 8 + 1;
                uint zGroups = 1;

                float[] pushConstant = {
                    size.X,
                    size.Y,
                    0.0f,
                    0.0f
                };

                byte[] pushConstantBytes = new byte[pushConstant.Length * 4];
                Buffer.BlockCopy(pushConstant, 0, pushConstantBytes, 0, pushConstantBytes.Length);

                uint viewCount = renderSceneBuffers.GetViewCount();
                for (uint view = 0; view < viewCount; view++) {
                    Rid inputImage = renderSceneBuffers.GetColorLayer(view);

                    RDUniform uniform = new RDUniform();
                    uniform.UniformType = RenderingDevice.UniformType.Image;
                    uniform.Binding = 0;
                    uniform.AddId(inputImage);
                    Rid uniformSet = UniformSetCacheRD.GetCache(_shader, 0, [uniform]);

                    long computeList = _rd.ComputeListBegin();
                    _rd.ComputeListBindComputePipeline(computeList, _pipeline);
                    _rd.ComputeListBindUniformSet(computeList, uniformSet, 0);
                    _rd.ComputeListSetPushConstant(computeList, pushConstantBytes, (uint) pushConstant.Length * 4);
                    _rd.ComputeListDispatch(computeList, xGroups, yGroups, zGroups);
                    _rd.ComputeListEnd();
                }
            }
        }
    }
}