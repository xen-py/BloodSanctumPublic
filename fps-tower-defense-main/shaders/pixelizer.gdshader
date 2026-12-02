/*
Shader from Godot Shaders - the free shader library.
godotshaders.com/shader/simple-ordered-dithering-and-screen-pixelation

This shader is under CC0 license. Feel free to use, improve and
change this shader according to your needs and consider sharing
the modified result to godotshaders.com.
*/
shader_type spatial;
render_mode unshaded, fog_disabled;

uniform float brightness: hint_range(0.01, 20.0, .01) = 0.26;
uniform float scale: hint_range(0.1, 10.0, .01) = 1.0;
uniform float resolution_downsampling: hint_range(1.0, 8.0, 1.0) = 4.0;
uniform sampler2D screen_texture: hint_screen_texture, filter_nearest, repeat_disable;

void vertex(){
	POSITION = vec4(VERTEX.xy, 1.0, 1.0);
}

void fragment() {
	vec2 UV_new = SCREEN_UV - mod(SCREEN_UV, 1.0/VIEWPORT_SIZE * resolution_downsampling);
	vec2 resolution = VIEWPORT_SIZE;
	vec3 color = texture(screen_texture, UV_new).rgb;
	float vignette = smoothstep(0.80, 0.1, distance(UV, vec2(0.5))) * 1.0;

	float v_x = smoothstep(0.45, 0.1, distance(UV.x, 0.5));
	float v_y = smoothstep(0.45, 0.1, distance(UV.y, 0.5));

	ALBEDO = vec3(color * brightness) * vignette;
}