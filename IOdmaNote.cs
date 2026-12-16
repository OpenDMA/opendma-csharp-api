using System;
using System.Collections.Generic;
using System.Text;

namespace OpenDMA.Api
{

    /// <summary>
    /// A Note represents a textual note associated with a commentable object and defines its ordering among the notes of that object.
    /// </summary>
    public interface IOdmaNote : IOdmaObject
    {

        /// <summary>
        /// Plain text of this note.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_NOTETEXT).GetString()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_NOTETEXT).Value</c>.
        /// 
        /// Property opendma:NoteText: String
        /// [SingleValue] [Writable] [Optional]
        /// Implementations supporting rich text formats such as HTML or Markdown must also make the plain text available through this property.
        /// </summary>
        string? NoteText { get; set; }

        /// <summary>
        /// Defines the note's ordering among the other notes of the same commentable object.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_NOTEORDER).GetInteger()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_NOTEORDER).Value</c>.
        /// 
        /// Property opendma:NoteOrder: Integer
        /// [SingleValue] [Writable] [Required]
        /// </summary>
        int NoteOrder { get; set; }

    }

}
