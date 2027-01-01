using UnityEngine;

public struct HairColorMaterials
{
    private readonly static Material _blondeColor = Resources.Load<Material>("WarAssets/Hairs/HairColors/Blonde");
    private readonly static Material _russetColor = Resources.Load<Material>("WarAssets/Hairs/HairColors/Russet");
    private readonly static Material _brunetteColor = Resources.Load<Material>("WarAssets/Hairs/HairColors/Brunette");
    private readonly static Material _blackColor = Resources.Load<Material>("WarAssets/Hairs/HairColors/Black");
    private readonly static Material _lightBrownColor = Resources.Load<Material>("WarAssets/Hairs/HairColors/LightBrown");


    public static Material Blonde = _blondeColor;
    public static Material Russet = _russetColor;
    public static Material Brunette = _brunetteColor;
    public static Material Black = _blackColor;
    public static Material LightBrown = _lightBrownColor;

    public static Material[] AllHairColorMaterials =
    {
        _blackColor, 
        _blondeColor,        
        _brunetteColor,        
        _lightBrownColor,
        _russetColor    
    };
}