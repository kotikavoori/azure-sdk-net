// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Collections.Generic;
using System.ClientModel.Primitives;
using System.ComponentModel;
using System.Text.Json;

namespace Azure.ResourceManager.MachineLearning.Models
{
    /// <summary> Compute start stop schedule properties. </summary>
    public partial class MachineLearningComputeStartStopSchedule : ComputeStartStopSchedule
    {
        internal MachineLearningComputeStartStopSchedule(string id, ProvisioningStatus? provisioningStatus, ScheduleStatus? status, ComputePowerAction? action, ComputeTriggerType? triggerType, Recurrence recurrence, Cron cron, ScheduleBase schedule, IDictionary<string, BinaryData> additionalBinaryDataProperties)
            : base(id, provisioningStatus, status, action, triggerType, recurrence, cron, schedule, additionalBinaryDataProperties)
        {
        }

        internal new static MachineLearningComputeStartStopSchedule DeserializeComputeStartStopSchedule(JsonElement element, ModelReaderWriterOptions options)
        {
            ComputeStartStopSchedule schedule = ComputeStartStopSchedule.DeserializeComputeStartStopSchedule(element, options);
            if (schedule is null)
            {
                return null;
            }

            return new MachineLearningComputeStartStopSchedule(
                schedule.Id,
                schedule.ProvisioningStatus,
                schedule.Status,
                schedule.Action,
                schedule.TriggerType,
                schedule.Recurrence,
                schedule.Cron,
                schedule.Schedule,
                null);
        }

        /// <summary> Required if triggerType is Recurrence. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public new RecurrenceTrigger Recurrence
        {
            get
            {
                return base.Recurrence is null || !base.Recurrence.Frequency.HasValue || !base.Recurrence.Interval.HasValue
                    ? null
                    : new RecurrenceTrigger(new RecurrenceFrequency(base.Recurrence.Frequency.Value.ToString()), base.Recurrence.Interval.Value);
            }
        }

        /// <summary> Required if triggerType is Cron. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public new CronTrigger Cron
        {
            get
            {
                return base.Cron is null ? null : new CronTrigger(base.Cron.Expression);
            }
        }
    }
}
