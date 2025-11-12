namespace CUPSE.Core
{
    public enum PowerType
    {
        // Meta
        Multiply,
        CancelMultiply,
        OrbicRehash,
        GrowQuadradius,
        TwoX,

        // Bombs
        Bombs,
        SmartBombs,
        SnakeTunneling,

        // Elevation - Single Tile
        RaiseTile,
        LowerTile,

        // Elevation - Area
        Plateau,
        Moat,
        TrenchRow,
        TrenchColumn,
        WallRow,
        WallColumn,

        // Invert
        InvertRadial,
        InvertRow,
        InvertColumn,

        // Dredge
        DredgeRadial,
        DredgeRow,
        DredgeColumn,

        // Learning/Teaching
        TeachRadial,
        TeachRow,
        TeachColumn,
        LearnRadial,
        LearnRow,
        LearnColumn,
        PilferRadial,
        PilferRow,
        PilferColumn,

        // Network Powers
        ParasiteRadial,
        ParasiteRow,
        ParasiteColumn,
        Scavenger,
        PowerPlant,
        NetworkBridge,

        // Movement Modifiers
        MoveAgain,
        MoveDiagonal,
        ClimbTile,
        FlatToSphere,
        Relocate,
        Hotspot,
        Switcheroo,
        Centerpult,

        // Stealth & Defense
        Invisible,
        JumpProof,

        // Scramble
        ScrambleRadial,
        ScrambleRow,
        ScrambleColumn,

        // Swap
        SwapRadial,
        SwapRow,
        SwapColumn,

        // Intel
        SpywareRadial,
        SpywareRow,
        SpywareColumn,
        OrbSpyRadial,
        OrbSpyRow,
        OrbSpyColumn,

        // Maintenance
        RefurbRadial,
        RefurbRow,
        RefurbColumn,

        // Debuffs
        BankruptRadial,
        BankruptRow,
        BankruptColumn,
        PurifyRadial,
        PurifyRow,
        PurifyColumn,
        TripwireRadial,
        TripwireRow,
        TripwireColumn,
        InhibitRadial,
        InhibitRow,
        InhibitColumn,

        // Attacks
        KamikazeRadial,
        KamikazeRow,
        KamikazeColumn,
        DestroyRadial,
        DestroyRow,
        DestroyColumn,
        AcidicRadial,
        AcidicRow,
        AcidicColumn,
        RecruitRadial,
        RecruitRow,
        RecruitColumn,

        // Special
        Beneficiary
    }

    public enum PowerScope
    {
        Self,
        Radial,
        Row,
        Column,
        Global
    }
}
