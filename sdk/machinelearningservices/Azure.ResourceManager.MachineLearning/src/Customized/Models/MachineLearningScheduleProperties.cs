// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.ResourceManager.MachineLearning.Models;

namespace Azure.ResourceManager.MachineLearning.Models
{
    /// <summary> Base definition of a schedule. </summary>
    public partial class MachineLearningScheduleProperties : ScheduleProperties
    {
        /// <summary> Initializes a new instance of <see cref="MachineLearningScheduleProperties"/>. </summary>
        public MachineLearningScheduleProperties(ScheduleActionBase action, TriggerBase trigger) : base(action, trigger)
        {
        }
    }
}
