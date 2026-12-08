namespace Modules.TrackModule.Enums
{
    /// <summary>What a zone is built of, around the walkway. Numbered: Unity stores enums as ints.</summary>
    public enum District
    {
        /// <summary>Open air: stepped towers, arch bridges and monoliths standing off in the distance.</summary>
        Skyline = 0,

        /// <summary>Jagged crystal cliffs rising close on either side.</summary>
        Canyon = 1,

        /// <summary>Ribbed rings the walkway runs through, the sky showing between them.</summary>
        Tunnel = 2,

        /// <summary>A suspension bridge over a sea of cloud, floating islands far out.</summary>
        SkyBridge = 3,
    }
}
