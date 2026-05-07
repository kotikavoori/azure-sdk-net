// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ComponentModel;
using Azure.Core;

namespace Azure.ResourceManager.NetApp.Mocking
{
    /// <summary> A class to add extension methods to ArmClient. </summary>
    public partial class MockableNetAppArmClient : ArmResource
    {
        // Custom xml docs have been removed; the generator already emits proper xml docs for
        // the resource-getter overloads. The methods listed below are present because they
        // (a) override the generated method's visibility with [EditorBrowsable(Never)] for
        // backward-compat, or (b) target a deprecated resource type retained for source
        // compatibility.

        /// <summary>
        /// Gets an object representing a <see cref="NetAppAccountBackupResource" /> along with the instance operations that can be performed on it but with no data.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual NetAppAccountBackupResource GetNetAppAccountBackupResource(ResourceIdentifier id)
        {
            NetAppAccountBackupResource.ValidateResourceId(id);
            return new NetAppAccountBackupResource(Client, id);
        }

        /// <summary>
        /// Gets an object representing a <see cref="NetAppVolumeBackupResource" /> along with the instance operations that can be performed on it but with no data.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual NetAppVolumeBackupResource GetNetAppVolumeBackupResource(ResourceIdentifier id)
        {
            NetAppVolumeBackupResource.ValidateResourceId(id);
            return new NetAppVolumeBackupResource(Client, id);
        }

        // The spec renames Volume to NetAppVolume for C#, and the generator emits
        // NetAppVolumeResource, but it still does not emit this ArmClient id-based getter.
        // Keep the manual getter to preserve the GA ArmClient extension surface.
        /// <summary>
        /// Gets an object representing a <see cref="NetAppVolumeResource" /> along with the instance operations that can be performed on it but with no data.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual NetAppVolumeResource GetNetAppVolumeResource(ResourceIdentifier id)
        {
            return new NetAppVolumeResource(Client, id);
        }

        // back-compatible.tsp excludes the legacy quota @@clientLocation from C# and applies a
        // C#-only location, which restores the generated SubscriptionResource collection/get
        // methods. The generator still does not emit this ArmClient id-based getter, so keep
        // the manual getter to preserve the GA extension surface.
        /// <summary>
        /// Gets an object representing a <see cref="NetAppSubscriptionQuotaItemResource" /> along with the instance operations that can be performed on it but with no data.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual NetAppSubscriptionQuotaItemResource GetNetAppSubscriptionQuotaItemResource(ResourceIdentifier id)
        {
            NetAppSubscriptionQuotaItemResource.ValidateResourceId(id);
            return new NetAppSubscriptionQuotaItemResource(Client, id);
        }
    }
}
