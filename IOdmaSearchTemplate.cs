using System;
using System.Collections.Generic;
using System.Text;

namespace OpenDMA.Api
{

    /// <summary>
    /// A SearchTemplate describes a reusable search template whose content follows the OpenDMA Portable Search Template Format (OPSTF).
    /// </summary>
    public interface IOdmaSearchTemplate : IOdmaObject
    {

        /// <summary>
        /// Display name of this search template.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_SEARCHTEMPLATENAME).GetString()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_SEARCHTEMPLATENAME).Value</c>.
        /// 
        /// Property opendma:SearchTemplateName: String
        /// [SingleValue] [Writable] [Required]
        /// </summary>
        string SearchTemplateName { get; set; }

        /// <summary>
        /// Description of this search template.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_SEARCHTEMPLATEDESCRIPTION).GetString()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_SEARCHTEMPLATEDESCRIPTION).Value</c>.
        /// 
        /// Property opendma:SearchTemplateDescription: String
        /// [SingleValue] [Writable] [Optional]
        /// </summary>
        string? SearchTemplateDescription { get; set; }

        /// <summary>
        /// Search template in the OpenDMA Portable Search Template Format (OPSTF), defined in Section III.3.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_PORTABLESEARCHTEMPLATE).GetContent()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_PORTABLESEARCHTEMPLATE).Value</c>.
        /// 
        /// Property opendma:PortableSearchTemplate: Content
        /// [SingleValue] [Writable] [Required]
        /// The content is a JSON object in the OpenDMA Portable Search Template Format (OPSTF), defined in Section III.3. Instantiating the template with user input produces an OpenDMA Object Search Expression in the opendma:ose query language.
        /// </summary>
        IOdmaContent PortableSearchTemplate { get; set; }

    }

}
