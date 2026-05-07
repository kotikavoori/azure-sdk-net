// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

#pragma warning disable CS1591

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.Core;

namespace Azure.ResourceManager.NetApp.Models
{
    // Backward compatibility: the v1.15.0 SDK exposed this account patch identity type as
    // `NetAppManagedServiceIdentityPatch`. The TypeSpec SDK now uses the shared
    // Azure.ResourceManager.Models.ManagedServiceIdentity model directly for NetAppAccountPatch.Identity.
    // Unlike NetAppElasticVolumePatchProperties, there is no generated NetApp-owned model
    // to rename with @@clientName or [CodeGenType], so this small shell preserves the old
    // public type name without participating in request serialization.
    //
    // The IJsonModel/IPersistableModel stubs satisfy the `ValidateModelReaderWriterPattern`
    // test (every public Models class must implement those interfaces). They throw because
    // this compatibility type has no functional body of its own. Production code uses the
    // generated NetAppAccountPatch.Identity property, whose type is ManagedServiceIdentity.
    public partial class NetAppManagedServiceIdentityPatch : IJsonModel<NetAppManagedServiceIdentityPatch>, IPersistableModel<NetAppManagedServiceIdentityPatch>
    {
        NetAppManagedServiceIdentityPatch IJsonModel<NetAppManagedServiceIdentityPatch>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options) => throw new NotSupportedException("Deprecated type.");
        void IJsonModel<NetAppManagedServiceIdentityPatch>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options) => throw new NotSupportedException("Deprecated type.");
        NetAppManagedServiceIdentityPatch IPersistableModel<NetAppManagedServiceIdentityPatch>.Create(BinaryData data, ModelReaderWriterOptions options) => throw new NotSupportedException("Deprecated type.");
        string IPersistableModel<NetAppManagedServiceIdentityPatch>.GetFormatFromOptions(ModelReaderWriterOptions options) => "J";
        BinaryData IPersistableModel<NetAppManagedServiceIdentityPatch>.Write(ModelReaderWriterOptions options) => throw new NotSupportedException("Deprecated type.");
    }
}
