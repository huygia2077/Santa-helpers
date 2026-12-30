public enum ItemName
{
    NONE,
    STATIC_OVEN,
    STATIC_TRASH_BIN,
    STATIC_DROPPER,
    STATIC_DROPPER_BIN,

    STATIC_EGGS,
    STATIC_FLOURS,
    STATIC_BUTTERS,
    
    DYNAMIC_CHOCOLATE, 
    DYNAMIC_VANI,
    DYNAMIC_COFFEE,

    DYNAMIC_ROUND,
    DYNAMIC_SQUARE,
    DYNAMIC_HUMAN__SHAPED,

    DYNAMIC_FLOUR,
    DYNAMIC_EGG,
    DYNAMIC_BUTTER,

    DYNAMIC_TRAY,
    DYNAMIC_BOWL,
    DYNAMIC_SPOON,

    DYNAMIC_DOUGH,

    DYNAMIC_SCREW,
    DYNAMIC_NUT,

    STATIC_LEVER,

    DYNAMIC_GIFTBOX,
    STATIC_GIFTBOX,
    STATIC_PACKER,
    STATIC_LETTER_PILE
}

public enum PKey{
    NICKNAME,
    MUSIC_VOLUMN,
    SFX_VOLUMN
}

public enum DoughState
{
    RAW,
    COOKED,
    OVERCOOKED
}


public enum ToyName
{
    NONE,
    // ==================== LEVEL 2 ====================
    ROBOT,              // SN - S-Tree
    TRAIN,              // SS - S-Tree

    DOLL,               // NS - N-Tree
    KITE,               // NN - N-Tree

    // ==================== LEVEL 3 - S-TREE ====================
    BIKE,               // SSS
    CHRISTMAS_TREE,     // SSN
    GPA6,                // SNS
    TEDDY_BEAR,          // SNN

    // ==================== LEVEL 3 - N-TREE ====================
    BACKPACK,                // NSS
    CLOWN_COSTUME,       // NSN
    TOY_CAR,             // NNS
    TOY_SWORD,           // NNN
}


public enum GBState { FREE, PACKAGED }