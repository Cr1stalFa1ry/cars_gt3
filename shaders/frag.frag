#version 330 core

out vec4 FragColor;

in vec2 TexCoord;
in vec3 normal;
in vec3 f_pos;

uniform sampler2D uTexture;

struct Material
{
    vec3 ambient;
    vec3 diffuse;
    vec3 specular;
    float shininess;
    float opacity;
};

uniform Material material;

struct DirLight
{
    vec3 direction;
    
    vec3 ambient;
    vec3 diffuse;
    vec3 specular;
};

struct PointLight
{
    vec3 position;
    
    float constant;
    float linear;
    float quadratic;

    vec3 ambient;
    vec3 diffuse;
    vec3 specular;
};

struct SpotLight
{
    vec3 position;
    vec3 direction;

    float cutOff;
    float outerCutOff;

    float constant;
    float linear;
    float quadratic;
    vec3 ambient;
    vec3 diffuse;
    vec3 specular;
};

#define MAX_NUM_LIGHTS 8

struct LightsInfo
{
    DirLight dirLight;
    PointLight pointLights[MAX_NUM_LIGHTS];
    SpotLight spotLights[MAX_NUM_LIGHTS];
    int numPLights;
    int numSLights;
};
uniform LightsInfo lights;

uniform vec3 campos;

vec3 CalcDirLight(DirLight light, Material material, vec3 normal, vec3 viewDir, vec3 texColor)
{
    vec3 lightDir = normalize(-light.direction);
    
    float diff = max(dot(normal, lightDir), 0.0);
    
    vec3 reflectDir = reflect(-lightDir, normal);
    float spec = pow(max(dot(viewDir, reflectDir), 0.0), material.shininess);
    
    vec3 ambient = light.ambient * material.ambient * texColor;
    vec3 diffuse = light.diffuse * diff * material.diffuse * texColor;
    vec3 specular = light.specular * spec * material.specular;
    
    return (ambient + diffuse + specular);
}

vec3 CalcPointLight(PointLight light, Material material, vec3 normal, vec3 fragPos, vec3 viewDir, vec3 texColor)
{
    vec3 lightDir = normalize(light.position - fragPos);
    
    float diff = max(dot(normal, lightDir), 0.0);
    
    vec3 reflectDir = reflect(-lightDir, normal);
    float spec = pow(max(dot(viewDir, reflectDir), 0.0), material.shininess);
   
    float distance = length(light.position - fragPos);
    float attenuation = 1.0 / (light.constant + light.linear * distance + light.quadratic * (distance * distance));
    
    vec3 ambient = light.ambient * material.ambient * texColor;
    vec3 diffuse = light.diffuse * diff * material.diffuse * texColor;
    vec3 specular = light.specular * spec * material.specular;
    
    ambient *= attenuation;
    diffuse *= attenuation;
    specular *= attenuation;
    return (ambient + diffuse + specular);
}

vec3 CalcSpotLight (SpotLight light, Material material, vec3 normal, vec3 fragPos, vec3 viewDir, vec3 texColor)
{
    vec3 lightDir = normalize (light.position - fragPos);
    vec3 result;
   
    float theta = dot (lightDir, normalize(-light.direction));
    
    if ( theta > light.cutOff )
    {
        vec3 ambient = light.ambient * material.ambient * texColor;
        vec3 norm = normalize(normal);
        float diff = max (dot(norm, lightDir), 0.0);
        vec3 diffuse = light.diffuse * diff * material.diffuse * texColor;
    
        vec3 viewDir = normalize(campos - fragPos);
        vec3 reflectDir = reflect (-lightDir, norm);
        float spec = pow (max(dot(viewDir, reflectDir), 0.0), material.shininess);
        vec3 specular = light.specular * spec * material.specular;
        
        float distance = length (light.position - fragPos);
        float attenuation = 1.0 / (light.constant + light.linear * distance + light.quadratic * (distance * distance));
        
        diffuse *= attenuation;
        specular *= attenuation;
        result = ambient + diffuse + specular;
    }

    else
    {
        result = light.ambient * material.ambient * texColor;
    }

    return result;
}

void main()
{
    vec4 texColor = texture(uTexture, TexCoord);
    float alpha = texColor.a * material.opacity;
    
    if(alpha < 0.1)
        discard;

    vec3 norm = normalize(normal);

    vec3 viewDir = normalize(campos - f_pos);

    vec3 result = CalcDirLight(lights.dirLight, material, norm, viewDir, texColor.rgb);

    for(int i = 0; i < lights.numPLights; i++)
        result += CalcPointLight(lights.pointLights[i], material, norm, f_pos, viewDir, texColor.rgb);

    for(int i = 0; i < lights.numSLights; i++)
        result += CalcSpotLight(lights.spotLights[i], material, norm, f_pos, viewDir, texColor.rgb);

    FragColor = vec4(result, alpha);
}
