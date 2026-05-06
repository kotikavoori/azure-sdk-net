// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ComponentModel;
using Azure.ResourceManager.MachineLearning.Models;

namespace Azure.ResourceManager.MachineLearning.Models
{
    /// <summary> The parameters for updating a machine learning workspace. </summary>
    public partial class MachineLearningWorkspacePatch : WorkspacePatch
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        public new MachineLearningPublicNetworkAccess? PublicNetworkAccess
        {
            get => base.PublicNetworkAccess?.ToString();
            set => base.PublicNetworkAccess = value?.ToString();
        }
    }
}
