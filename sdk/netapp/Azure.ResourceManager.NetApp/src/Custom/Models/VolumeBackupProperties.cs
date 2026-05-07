// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ComponentModel;

namespace Azure.ResourceManager.NetApp.Models
{
    // client.tsp renames the TypeSpec VolumeBackupProperties model to
    // NetAppVolumeBackupConfiguration so the generated model has the NetApp prefix. Keep the
    // old v1.15 name as a hidden subclass for source compatibility. Deserialization is handled
    // by the generated base type; this shim is excluded from the IJsonModel/IPersistableModel
    // pattern check because delegating serialization to the base would recurse through
    // ModelReaderWriter.Write(this) using the shim's runtime type.
    /// <summary> Volume Backup Properties (legacy alias of <see cref="NetAppVolumeBackupConfiguration"/>). </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public partial class VolumeBackupProperties : NetAppVolumeBackupConfiguration
    {
    }
}
