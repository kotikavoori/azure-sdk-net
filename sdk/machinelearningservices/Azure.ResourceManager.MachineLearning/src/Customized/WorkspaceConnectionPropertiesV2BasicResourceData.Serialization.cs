// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

// Customized: generator bug - ArmResource base lacks virtual JsonModelWriteCore

#nullable disable

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Azure;
using Azure.Core;
using Azure.ResourceManager;
using Azure.ResourceManager.MachineLearning.Models;
using Azure.ResourceManager.Models;

namespace Azure.ResourceManager.MachineLearning
{
    /// <summary> Concrete proxy resource types can be created by aliasing this type using a specific property type. </summary>
    public partial class WorkspaceConnectionPropertiesV2BasicResourceData : ArmResource, IJsonModel<WorkspaceConnectionPropertiesV2BasicResourceData>
    {
        /// <summary> Initializes a new instance of <see cref="WorkspaceConnectionPropertiesV2BasicResourceData"/> for deserialization. </summary>
        internal WorkspaceConnectionPropertiesV2BasicResourceData()
        {
        }

        /// <param name="data"> The data to parse. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        protected virtual object PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<WorkspaceConnectionPropertiesV2BasicResourceData>)this).GetFormatFromOptions(options) : options.Format;
            switch (format)
            {
                case "J":
                    using (JsonDocument document = JsonDocument.Parse(data, ModelSerializationExtensions.JsonDocumentOptions))
                    {
                        return DeserializeWorkspaceConnectionPropertiesV2BasicResourceData(document.RootElement, options);
                    }
                default:
                    throw new FormatException($"The model {nameof(WorkspaceConnectionPropertiesV2BasicResourceData)} does not support reading '{options.Format}' format.");
            }
        }

        /// <param name="options"> The client options for reading and writing models. </param>
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<WorkspaceConnectionPropertiesV2BasicResourceData>)this).GetFormatFromOptions(options) : options.Format;
            switch (format)
            {
                case "J":
                    return ModelReaderWriter.Write(this, options, AzureResourceManagerMachineLearningContext.Default);
                default:
                    throw new FormatException($"The model {nameof(WorkspaceConnectionPropertiesV2BasicResourceData)} does not support writing '{options.Format}' format.");
            }
        }

        /// <param name="options"> The client options for reading and writing models. </param>
        BinaryData IPersistableModel<WorkspaceConnectionPropertiesV2BasicResourceData>.Write(ModelReaderWriterOptions options) => PersistableModelWriteCore(options);

        /// <param name="data"> The data to parse. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        WorkspaceConnectionPropertiesV2BasicResourceData IPersistableModel<WorkspaceConnectionPropertiesV2BasicResourceData>.Create(BinaryData data, ModelReaderWriterOptions options) => (WorkspaceConnectionPropertiesV2BasicResourceData)PersistableModelCreateCore(data, options);

        /// <param name="options"> The client options for reading and writing models. </param>
        string IPersistableModel<WorkspaceConnectionPropertiesV2BasicResourceData>.GetFormatFromOptions(ModelReaderWriterOptions options) => "J";

        /// <param name="workspaceConnectionPropertiesV2BasicResourceData"> The <see cref="WorkspaceConnectionPropertiesV2BasicResourceData"/> to serialize into <see cref="RequestContent"/>. </param>
        internal static RequestContent ToRequestContent(WorkspaceConnectionPropertiesV2BasicResourceData workspaceConnectionPropertiesV2BasicResourceData)
        {
            if (workspaceConnectionPropertiesV2BasicResourceData == null)
            {
                return null;
            }
            return RequestContent.Create(workspaceConnectionPropertiesV2BasicResourceData, ModelSerializationExtensions.WireOptions);
        }

        /// <param name="response"> The <see cref="Response"/> to deserialize the <see cref="WorkspaceConnectionPropertiesV2BasicResourceData"/> from. </param>
        internal static WorkspaceConnectionPropertiesV2BasicResourceData FromResponse(Response response)
        {
            using JsonDocument document = JsonDocument.Parse(response.Content, ModelSerializationExtensions.JsonDocumentOptions);
            return DeserializeWorkspaceConnectionPropertiesV2BasicResourceData(document.RootElement, ModelSerializationExtensions.WireOptions);
        }

        /// <param name="writer"> The JSON writer. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        void IJsonModel<WorkspaceConnectionPropertiesV2BasicResourceData>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            writer.WriteStartObject();
            JsonModelWriteCore(writer, options);
            writer.WriteEndObject();
        }

        /// <param name="writer"> The JSON writer. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        protected new void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<WorkspaceConnectionPropertiesV2BasicResourceData>)this).GetFormatFromOptions(options) : options.Format;
            if (format != "J")
            {
                throw new FormatException($"The model {nameof(WorkspaceConnectionPropertiesV2BasicResourceData)} does not support writing '{format}' format.");
            }
            writer.WritePropertyName("properties"u8);
            writer.WriteObjectValue(Properties, options);
        }

        /// <param name="reader"> The JSON reader. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        WorkspaceConnectionPropertiesV2BasicResourceData IJsonModel<WorkspaceConnectionPropertiesV2BasicResourceData>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options) => (WorkspaceConnectionPropertiesV2BasicResourceData)JsonModelCreateCore(ref reader, options);

        /// <param name="reader"> The JSON reader. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        protected virtual object JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<WorkspaceConnectionPropertiesV2BasicResourceData>)this).GetFormatFromOptions(options) : options.Format;
            if (format != "J")
            {
                throw new FormatException($"The model {nameof(WorkspaceConnectionPropertiesV2BasicResourceData)} does not support reading '{format}' format.");
            }
            using JsonDocument document = JsonDocument.ParseValue(ref reader);
            return DeserializeWorkspaceConnectionPropertiesV2BasicResourceData(document.RootElement, options);
        }

        /// <param name="element"> The JSON element to deserialize. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        internal static WorkspaceConnectionPropertiesV2BasicResourceData DeserializeWorkspaceConnectionPropertiesV2BasicResourceData(JsonElement element, ModelReaderWriterOptions options)
        {
            if (element.ValueKind == JsonValueKind.Null)
            {
                return null;
            }
            ResourceIdentifier id = default;
            string name = default;
            ResourceType resourceType = default;
            SystemData systemData = default;
            IDictionary<string, BinaryData> additionalBinaryDataProperties = new ChangeTrackingDictionary<string, BinaryData>();
            WorkspaceConnectionPropertiesV2 properties = default;
            foreach (var prop in element.EnumerateObject())
            {
                if (prop.NameEquals("id"u8))
                {
                    if (prop.Value.ValueKind == JsonValueKind.Null)
                    {
                        continue;
                    }
                    id = new ResourceIdentifier(prop.Value.GetString());
                    continue;
                }
                if (prop.NameEquals("name"u8))
                {
                    name = prop.Value.GetString();
                    continue;
                }
                if (prop.NameEquals("type"u8))
                {
                    if (prop.Value.ValueKind == JsonValueKind.Null)
                    {
                        continue;
                    }
                    resourceType = new ResourceType(prop.Value.GetString());
                    continue;
                }
                if (prop.NameEquals("systemData"u8))
                {
                    if (prop.Value.ValueKind == JsonValueKind.Null)
                    {
                        continue;
                    }
                    systemData = ModelReaderWriter.Read<SystemData>(new BinaryData(Encoding.UTF8.GetBytes(prop.Value.GetRawText())), ModelSerializationExtensions.WireOptions, AzureResourceManagerMachineLearningContext.Default);
                    continue;
                }
                if (prop.NameEquals("properties"u8))
                {
                    properties = WorkspaceConnectionPropertiesV2.DeserializeWorkspaceConnectionPropertiesV2(prop.Value, options);
                    continue;
                }
                if (options.Format != "W")
                {
                    additionalBinaryDataProperties.Add(prop.Name, BinaryData.FromString(prop.Value.GetRawText()));
                }
            }
            return new WorkspaceConnectionPropertiesV2BasicResourceData(
                id,
                name,
                resourceType,
                systemData,
                additionalBinaryDataProperties,
                properties);
        }
    }
}
