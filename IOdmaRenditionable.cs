using System;
using System.Collections.Generic;
using System.Text;

namespace OpenDMA.Api
{

    /// <summary>
    /// The Renditionable aspect exposes the renditions derived from an object.
    /// </summary>
    public interface IOdmaRenditionable : IOdmaObject
    {

        /// <summary>
        /// Set of renditions derived from this object.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_RENDITIONS).GetReferenceEnumerable()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_RENDITIONS).Value</c>.
        /// 
        /// Property opendma:Renditions: Reference to Rendition (opendma)
        /// [MultiValue] [ReadOnly] [Optional]
        /// </summary>
        IEnumerable<IOdmaRendition> Renditions { get; }

    }

}
