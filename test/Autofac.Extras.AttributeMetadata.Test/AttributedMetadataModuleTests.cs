// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Core;

namespace Autofac.Extras.AttributeMetadata.Test;

public class AttributedMetadataModuleTests
{
    [Fact]
    public void AttachToComponentRegistration_NullRegistration()
    {
        var module = new AttachableMetadataModule();

        Assert.Throws<ArgumentNullException>(() => module.Attach(null!));
    }

    /// <summary>
    /// Exposes the protected attachment point so the argument guard can be exercised directly.
    /// </summary>
    private sealed class AttachableMetadataModule : AttributedMetadataModule
    {
        public void Attach(IComponentRegistration registration) => AttachToComponentRegistration(null!, registration);
    }
}
