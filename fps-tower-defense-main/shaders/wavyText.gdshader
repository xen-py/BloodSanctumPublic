shader_type canvas_item;

uniform sampler2D SCREEN_TEXTURE : hint_screen_texture, filter_linear_mipmap;

uniform float time;

uniform float intensity = 0.02;
uniform float frequency = 20.0;
uniform float speed = 5.0;

void fragment() {
    vec2 uv = SCREEN_UV;
    uv.y += intensity * sin(uv.x * frequency + time * speed);
    COLOR = texture(SCREEN_TEXTURE, uv);
}
