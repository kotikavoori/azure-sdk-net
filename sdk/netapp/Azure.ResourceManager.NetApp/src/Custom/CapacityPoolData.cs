// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ComponentModel;
using Azure.ResourceManager.Models;

namespace Azure.ResourceManager.NetApp
{
    /// <summary>
    /// A class representing the CapacityPool data model.
    /// Capacity pool resource
    /// </summary>
    public partial class CapacityPoolData : TrackedResourceData
    {
        // Backward-compat: the generated CustomThroughputMibps property now comes from
        // client.tsp as float?. Keep the hidden integer alias that was introduced during
        // migration, but delegate it to the generated public property so both names stay
        // synchronized.
        /// <summary> Maximum throughput in MiB/s (integer). </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int? CustomThroughputMibpsInt
        {
            get => CustomThroughputMibps.HasValue ? (int)CustomThroughputMibps.Value : null;
            set => CustomThroughputMibps = value;
        }
    }
}
