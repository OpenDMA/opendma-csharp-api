using System;
using System.Collections.Generic;
using System.Text;

namespace OpenDMA.Api
{

    /// <summary>
    /// An Annotation represents graphical annotations associated with an object, optionally targeting a specific content element. It can expose native viewer-specific data and a portable XFDF representation.
    /// </summary>
    public interface IOdmaAnnotation : IOdmaObject
    {

        /// <summary>
        /// The content element this annotation applies to, or null for primary content element.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_ANNOTATEDCONTENT).GetReference()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_ANNOTATEDCONTENT).Value</c>.
        /// 
        /// Property opendma:AnnotatedContent: Reference to ContentElement (opendma)
        /// [SingleValue] [Writable] [Optional]
        /// </summary>
        IOdmaContentElement? AnnotatedContent { get; set; }

        /// <summary>
        /// The native viewer specific data.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_ANNOTATIONDATA).GetContent()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_ANNOTATIONDATA).Value</c>.
        /// 
        /// Property opendma:AnnotationData: Content
        /// [SingleValue] [Writable] [Optional]
        /// </summary>
        IOdmaContent? AnnotationData { get; set; }

        /// <summary>
        /// The format of the native viewer specific data.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_ANNOTATIONFORMAT).GetString()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_ANNOTATIONFORMAT).Value</c>.
        /// 
        /// Property opendma:AnnotationFormat: String
        /// [SingleValue] [Writable] [Optional]
        /// </summary>
        string? AnnotationFormat { get; set; }

        /// <summary>
        /// An XFDF 3.0 document conforming to ISO 19444-1:2019 that represents the graphical annotations.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_PORTABLEANNOTATION).GetContent()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_PORTABLEANNOTATION).Value</c>.
        /// 
        /// Property opendma:PortableAnnotation: Content
        /// [SingleValue] [Writable] [Optional]
        /// </summary>
        IOdmaContent? PortableAnnotation { get; set; }

    }

}
