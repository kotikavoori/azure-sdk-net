// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

namespace Azure.ResourceManager.MachineLearning.Models
{
    // Backward-compat type alias for ErrorResponse (ARM common type)
    // Only needed for the backward-compat model factory overload
    public class MachineLearningError : ErrorResponse
    {
        internal MachineLearningError() : base() { }
    }
}
