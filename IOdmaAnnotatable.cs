using System;
using System.Collections.Generic;
using System.Text;

namespace OpenDMA.Api
{

    /// <summary>
    /// The Annotatable aspect exposes the graphical annotations associated with an object.
    /// </summary>
    public interface IOdmaAnnotatable : IOdmaObject
    {

        /// <summary>
        /// Set of graphical annotations associated with this object.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_ANNOTATIONS).GetReferenceEnumerable()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_ANNOTATIONS).Value</c>.
        /// 
        /// Property opendma:Annotations: Reference to Annotation (opendma)
        /// [MultiValue] [ReadOnly] [Optional]
        /// </summary>
        IEnumerable<IOdmaAnnotation> Annotations { get; }

    }

}
