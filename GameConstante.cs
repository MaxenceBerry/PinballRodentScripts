using UnityEngine;

public static class GameConstante
{

    // Path
    public static readonly string PATH_TO_SAVE_TABLE_1 = Application.persistentDataPath + "StarSavedListTable1.pr26";
    public static readonly string PATH_TO_SAVE_TABLE_2 = Application.persistentDataPath + "StarSavedListTable2.pr26";

    //Scene Name
    public const string STR_NAME_SELECT_SCENE_MAIN_MENU = "TableSelect";

    public const string STR_NAME_SELECT_SCENE_TABLE_1 = "Table_1";
    public const string STR_NAME_SELECT_SCENE_TABLE_2 = "Table_2";


    // Input
    public const float DEAD_ZONE = 0.01f;

    // Pinball
    public const float FLT_MAX_SPEED_CONTROLLABLE = 5f;
    public const float FLT_MAX_SPEED = 20f;
    public const float FLT_MIN_SPEED = 0.05f;
    public const float FLT_MIN_DEPLACEMENT = 0.01f;
    public const float FLT_MIN_DIST_PENETRATION = 0.005f;
    public const float FLT_MARGE_PENETRATION = 0.001f;

    public const float FLT_ACCELERATE_INPUT_PLAYER = 5f;
    public const float FLT_ACCELERATE_GRAVITATION = 20f;
    public const float FLT_FRICTION = 0.1f;
    public const float FLT_INERTIA = 0f;
    public const float FLT_TURN_FACTOR_HIGH_SPEED = 0.1f;

    // Camera
    public const float FLT_MAX_SPEED_CAMERA = 20f;
    public const float FLT_MIN_LOOK_AHEAD_DISTANCE = 1f;
    public const float FLT_MAX_LOOK_AHEAD_DISTANCE = 5f;
    public const float FLT_LOOK_AHEAD_SMOOTH_TIME = 0.5f;




    // Wall
    public const float FLT_ELASTICITY_RESTITUTION = 0.8f;

    // Bumper
    public const float FLT_BUMPER_BOOST = 100f;

    // Slope
    public enum SlopeDirection
    {
        NONE,
        TOP,
        TOPRIGHT,
        RIGHT,
        BOTTOMRIGHT,
        BOTTOM,
        BOTTOMLEFT,
        LEFT,
        TOPLEFT
    }
    public enum SlopeAngle
    {
        NONE,
        TRENTE,
        QUARANTECINQ,
        SOIXANTE
    }

    // Sound
    public const float FLT_PINBALL_ROLL_VOLUME_RATIO = 0.05f;
    public const float FLT_MIN_PINBALL_ROLL_VOLUME = 0.0f;
    public const float FLT_MAX_PINBALL_ROLL_VOLUME = 1.0f;
    public const float FLT_PINBALL_ROLL_PITCH_RATIO = 0.2f;
    public const float FLT_MIN_PINBALL_ROLL_PITCH = 0.5f;
    public const float FLT_MAX_PINBALL_ROLL_PITCH = 2.0f;
    public const float FLT_PINBALL_HIT_VOLUME_RATIO = 0.1f;
    public const float FLT_BUMPER_HIT_VOLUME_RATIO = 1.0f;
    


}
