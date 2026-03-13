// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ComponentModel;
using Azure.ResourceManager.MachineLearning.Models;

namespace Azure.ResourceManager.MachineLearning.Models
{
    /// <summary> The MachineLearningEncryptionSetting. </summary>
    public partial class MachineLearningEncryptionSetting : EncryptionProperty
    {
        /// <summary> Initializes a new instance of MachineLearningEncryptionSetting. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public MachineLearningEncryptionSetting(EncryptionStatus status, KeyVaultProperties keyVaultProperties) : base(keyVaultProperties, status)
        {
        }
    }
}
