// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.ResourceManager.MachineLearning.Models;

namespace Azure.ResourceManager.MachineLearning.Models
{
    /// <summary> Optimization objective. </summary>
    public partial class MachineLearningObjective : Objective
    {
        /// <summary> Initializes a new instance of <see cref="MachineLearningObjective"/>. </summary>
        public MachineLearningObjective(Goal goal, string primaryMetric) : base(goal, primaryMetric)
        {
        }
    }
}
