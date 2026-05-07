// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ComponentModel;
using Azure.Core;

namespace Azure.ResourceManager.NetApp.Models
{
    // client.tsp renames the TypeSpec VolumeGroupVolumeProperties model to
    // NetAppVolumeGroupVolume so the generated model has the NetApp prefix. Keep the old
    // v1.15 name as a hidden subclass for source compatibility. Deserialization is handled
    // by the generated base type; this shim is excluded from the IJsonModel/IPersistableModel
    // pattern check because delegating serialization to the base would recurse through
    // ModelReaderWriter.Write(this) using the shim's runtime type.
    /// <summary> Volume group volume properties (legacy alias of <see cref="NetAppVolumeGroupVolume"/>). </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public partial class VolumeGroupVolumeProperties : NetAppVolumeGroupVolume
    {
        // Legacy ctor: subnetId as string.
        /// <summary> Initializes a new instance of <see cref="VolumeGroupVolumeProperties"/>. </summary>
        public VolumeGroupVolumeProperties(string creationToken, long usageThreshold, string subnetId)
            : base(creationToken, usageThreshold, new ResourceIdentifier(subnetId))
        {
        }

        // Legacy ctor: subnetId as ResourceIdentifier.
        /// <summary> Initializes a new instance of <see cref="VolumeGroupVolumeProperties"/>. </summary>
        public VolumeGroupVolumeProperties(string creationToken, long usageThreshold, ResourceIdentifier subnetId)
            : base(creationToken, usageThreshold, subnetId)
        {
        }

        // Formerly ProximityPlacementGroup; renamed to ProximityPlacementGroupId.
        /// <summary> Compatibility alias for <see cref="NetAppVolumeGroupVolume.ProximityPlacementGroupId"/>. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ResourceIdentifier ProximityPlacementGroup
        {
            get => ProximityPlacementGroupId;
            set => ProximityPlacementGroupId = value;
        }
    }
}
