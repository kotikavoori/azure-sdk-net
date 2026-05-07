// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

namespace Azure.ResourceManager.NetApp.Models
{
    // The spec uses @@clientName to preserve the GA `IPAddress` casing. The generator
    // references that name from constructors/serialization but does not emit a property
    // declaration for the all-caps acronym, so this partial declares the generated member.
    public partial class NicInfo
    {
        /// <summary> IP Address. </summary>
        public string IPAddress { get; }
    }
}
