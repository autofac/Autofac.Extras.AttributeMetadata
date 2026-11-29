// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Builder;
using Autofac.Extras.AttributeMetadata.Test.Stubs;
using Autofac.Features.Scanning;

namespace Autofac.Extras.AttributeMetadata.Test;

public class AutofacAttributeExtensionsTestsSplit
{
    [Fact]
    public void WithAttributedMetadata_NullScanningBuilder()
    {
        IRegistrationBuilder<object, ScanningActivatorData, DynamicRegistrationStyle> builder = null!;

        Assert.Throws<ArgumentNullException>(() => { builder.WithAttributedMetadata(); });
    }

    [Fact]
    public void WithAttributedMetadata_NullSingleRegistrationBuilder()
    {
        IRegistrationBuilder<ReflectedComponent, ConcreteReflectionActivatorData, SingleRegistrationStyle> builder = null!;

        Assert.Throws<ArgumentNullException>(() => { builder.WithAttributedMetadata(); });
    }

    [Fact]
    public void WithAttributedMetadata_NullTypedViewBuilder()
    {
        IRegistrationBuilder<object, ScanningActivatorData, DynamicRegistrationStyle> builder = null!;

        Assert.Throws<ArgumentNullException>(() => { builder.WithAttributedMetadata<IDataAndCountView>(); });
    }
}
