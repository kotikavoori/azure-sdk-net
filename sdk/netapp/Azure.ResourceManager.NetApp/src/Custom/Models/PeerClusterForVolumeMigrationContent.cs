// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;

namespace Azure.ResourceManager.NetApp.Models
{
    // The spec uses @@clientName to preserve the GA `PeerIPAddresses` casing. The generator
    // references that name from constructors/serialization but does not emit a property
    // declaration for the all-caps acronym, so this partial declares the generated member.
    public partial class PeerClusterForVolumeMigrationContent
    {
        /// <summary> A list of IC-LIF IPs that can be used to connect to the On-prem cluster. </summary>
        public IList<string> PeerIPAddresses { get; }
    }
}
