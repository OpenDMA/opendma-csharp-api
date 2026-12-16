using System;
using System.Collections.Generic;
using System.Text;

namespace OpenDMA.Api
{

    /// <summary>
    /// A Rendition represents an alternative representation of an object. Repositories can accept externally provided renditions or generate them internally, either upfront or on request. If a server knows that it cannot provide a rendition, it should not expose a Rendition object for that type of rendition.
    /// </summary>
    public interface IOdmaRendition : IOdmaObject
    {

        /// <summary>
        /// Binary data of rendition, if online.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_RENDITIONDATA).GetContent()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_RENDITIONDATA).Value</c>.
        /// 
        /// Property opendma:RenditionData: Content
        /// [SingleValue] [Writable] [Optional]
        /// Reading this property when the rendition is not yet available requests its generation, unless opendma:RenditionFailed is true. The read may take longer than usual, time out, or fail with an error.
        /// </summary>
        IOdmaContent? RenditionData { get; set; }

        /// <summary>
        /// The content type (aka MIME type) of the rendition data.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_RENDITIONCONTENTTYPE).GetString()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_RENDITIONCONTENTTYPE).Value</c>.
        /// 
        /// Property opendma:RenditionContentType: String
        /// [SingleValue] [Writable] [Required]
        /// </summary>
        string RenditionContentType { get; set; }

        /// <summary>
        /// Internal name of this rendition.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_RENDITIONNAME).GetString()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_RENDITIONNAME).Value</c>.
        /// 
        /// Property opendma:RenditionName: String
        /// [SingleValue] [Writable] [Optional]
        /// </summary>
        string? RenditionName { get; set; }

        /// <summary>
        /// Indicates if the rendition data is available on the server, or if it is created on request.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_RENDITIONONLINE).GetBoolean()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_RENDITIONONLINE).Value</c>.
        /// 
        /// Property opendma:RenditionOnLine: Boolean
        /// [SingleValue] [Writable] [Required]
        /// A true value indicates that the rendition is available on the server and can be downloaded immediately. Setting this property to true requests background generation if the rendition is not yet available, unless opendma:RenditionFailed is true.
        /// </summary>
        bool RenditionOnLine { get; set; }

        /// <summary>
        /// Indicates that the generation of this rendition has failed.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_RENDITIONFAILED).GetBoolean()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_RENDITIONFAILED).Value</c>.
        /// 
        /// Property opendma:RenditionFailed: Boolean
        /// [SingleValue] [ReadOnly] [Optional]
        /// A true value indicates that the server has already tried to generate this rendition and failed. The server will not attempt to generate it again when requested.
        /// </summary>
        bool? RenditionFailed { get; }

    }

}
