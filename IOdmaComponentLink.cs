using System;
using System.Collections.Generic;
using System.Text;

namespace OpenDMA.Api
{

    /// <summary>
    /// A ComponentLink represents a link from a composite document to a component document and defines its ordering among the components of that composite document.
    /// </summary>
    public interface IOdmaComponentLink : IOdmaObject
    {

        /// <summary>
        /// The Composite Document that owns this Link.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_PARENTCOMPOSITE).GetReference()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_PARENTCOMPOSITE).Value</c>.
        /// 
        /// Property opendma:ParentComposite: Reference to CompositeDocument (opendma)
        /// [SingleValue] [Writable] [Required]
        /// </summary>
        IOdmaCompositeDocument ParentComposite { get; set; }

        /// <summary>
        /// Component Document contained in the Composite Document.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_COMPONENT).GetReference()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_COMPONENT).Value</c>.
        /// 
        /// Property opendma:Component: Reference to Document (opendma)
        /// [SingleValue] [Writable] [Required]
        /// </summary>
        IOdmaDocument Component { get; set; }

        /// <summary>
        /// Defines the component's ordering among the other components of the same parent composite document.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_COMPONENTORDER).GetInteger()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_COMPONENTORDER).Value</c>.
        /// 
        /// Property opendma:ComponentOrder: Integer
        /// [SingleValue] [Writable] [Required]
        /// </summary>
        int ComponentOrder { get; set; }

    }

}
