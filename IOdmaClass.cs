using System;
using System.Collections.Generic;
using System.Text;

namespace OpenDMA.Api
{

    /// <summary>
    /// The Class specific version of the <see cref="OdmaObject"/> interface
    /// offering short-cuts to all defined OpenDMA properties.
    ///
    /// Describes Classes and Aspects in OpenDMA. Every object in OpenDMA has a reference to an instance of this class describing it.
    /// </summary>
    public interface IOdmaClass : IOdmaObject
    {

        /// <summary>
        /// The name part of the qualified name of the class described by this object.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_NAME).GetString()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_NAME).Value</c>.
        /// 
        /// Property opendma:Name: String
        /// [SingleValue] [Writable] [Required]
        /// The qualified name is a technical identifier that typically has some restrictions, e.g. for database table names. The DisplayName in contrast is tailored for end users.
        /// </summary>
        string Name { get; set; }

        /// <summary>
        /// The namespace part of the qualified name of the class described by this object.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_NAMESPACE).GetString()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_NAMESPACE).Value</c>.
        /// 
        /// Property opendma:Namespace: String
        /// [SingleValue] [Writable] [Required]
        /// The qualified name is a technical identifier that typically has some restrictions, e.g. for database table names. The DisplayName in contrast is tailored for end users.
        /// </summary>
        string Namespace { get; set; }

        /// <summary>
        /// Text shown to end users to refer to this class.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_DISPLAYNAME).GetString()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_DISPLAYNAME).Value</c>.
        /// 
        /// Property opendma:DisplayName: String
        /// [SingleValue] [Writable] [Required]
        /// The qualified name is a technical identifier that typically has some restrictions, e.g. for database table names. The DisplayName in contrast is tailored for end users.
        /// </summary>
        string DisplayName { get; set; }

        /// <summary>
        /// Super class of this class or aspect..<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_SUPERCLASS).GetReference()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_SUPERCLASS).Value</c>.
        /// 
        /// Property opendma:SuperClass: Reference to Class (opendma)
        /// [SingleValue] [ReadOnly] [Optional]
        /// OpenDMA guarantees this relationship to be loop-free. You can use it to explore the class hierarchy starting from the class described by this object. All effective properties of the superclass are inherited, except those replaced by valid reference-property overrides declared by this class or aspect.
        /// </summary>
        IOdmaClass? SuperClass { get; }

        /// <summary>
        /// List of aspects that are included in this class.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_INCLUDEDASPECTS).GetReferenceEnumerable()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_INCLUDEDASPECTS).Value</c>.
        /// 
        /// Property opendma:IncludedAspects: Reference to Class (opendma)
        /// [MultiValue] [Writable] [Optional]
        /// Set of valid aspect objects whose effective properties contribute to the effective properties of this class. If this object describes an aspect, this set must be empty. Properties contributed by aspects included in a superclass are inherited through that superclass's effective properties; those aspects do not need to be repeated in this set.
        /// </summary>
        IEnumerable<IOdmaClass> IncludedAspects { get; }

        /// <summary>
        /// List of properties declared by this class.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_DECLAREDPROPERTIES).GetReferenceEnumerable()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_DECLAREDPROPERTIES).Value</c>.
        /// 
        /// Property opendma:DeclaredProperties: Reference to PropertyInfo (opendma)
        /// [MultiValue] [Writable] [Optional]
        /// Set of opendma:PropertyInfo objects describing properties declared directly by this class or aspect, including new properties and overrides of inherited reference properties. All elements of this set are also contained in opendma:Properties. An override must have the same qualified name, Reference data type, and cardinality as the inherited property. Its opendma:ReferenceClass must be the same as, extend, or be extended by the inherited property's opendma:ReferenceClass. DisplayName, Required, ReadOnly, Hidden, System, and Choices may differ. Non-reference properties cannot be overridden. Qualified names must remain unique in the effective properties set.
        /// </summary>
        IEnumerable<IOdmaPropertyInfo> DeclaredProperties { get; }

        /// <summary>
        /// List of effective properties.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_PROPERTIES).GetReferenceEnumerable()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_PROPERTIES).Value</c>.
        /// 
        /// Property opendma:Properties: Reference to PropertyInfo (opendma)
        /// [MultiValue] [ReadOnly] [Optional]
        /// Derived, read-only set of opendma:PropertyInfo objects describing the effective properties of this class or aspect. It combines opendma:DeclaredProperties, the effective properties of opendma:SuperClass except those replaced by valid overrides in opendma:DeclaredProperties, and the effective properties of all aspects listed in opendma:IncludedAspects. Overrides are permitted only for reference properties with the same qualified name and cardinality, and with an unchanged, narrowed, or widened opendma:ReferenceClass as defined by the extension relationship. Each qualified property name occurs only once in this set.
        /// </summary>
        IEnumerable<IOdmaPropertyInfo> Properties { get; }

        /// <summary>
        /// Indicates if this object represents an Aspect (true) or a Class (false).<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_ASPECT).GetBoolean()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_ASPECT).Value</c>.
        /// 
        /// Property opendma:Aspect: Boolean
        /// [SingleValue] [ReadOnly] [Required]
        /// </summary>
        bool Aspect { get; }

        /// <summary>
        /// Indicates if this class should be hidden from end users and probably administrators.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_HIDDEN).GetBoolean()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_HIDDEN).Value</c>.
        /// 
        /// Property opendma:Hidden: Boolean
        /// [SingleValue] [Writable] [Required]
        /// </summary>
        bool Hidden { get; set; }

        /// <summary>
        /// Indicates if instances of this class are owned and managed by the system.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_SYSTEM).GetBoolean()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_SYSTEM).Value</c>.
        /// 
        /// Property opendma:System: Boolean
        /// [SingleValue] [Writable] [Required]
        /// </summary>
        bool System { get; set; }

        /// <summary>
        /// Indicates if instances of this class can by retrieved by their Id.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_RETRIEVABLE).GetBoolean()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_RETRIEVABLE).Value</c>.
        /// 
        /// Property opendma:Retrievable: Boolean
        /// [SingleValue] [ReadOnly] [Required]
        /// </summary>
        bool Retrievable { get; }

        /// <summary>
        /// Indicates if instances of this class can be retrieved in a search.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_SEARCHABLE).GetBoolean()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_SEARCHABLE).Value</c>.
        /// 
        /// Property opendma:Searchable: Boolean
        /// [SingleValue] [ReadOnly] [Required]
        /// </summary>
        bool Searchable { get; }

        /// <summary>
        /// Indicates if instances of this class can be retrieved in a full-text search expression (FTSE).<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_FULLTEXTSEARCHABLE).GetBoolean()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_FULLTEXTSEARCHABLE).Value</c>.
        /// 
        /// Property opendma:FullTextSearchable: Boolean
        /// [SingleValue] [ReadOnly] [Required]
        /// </summary>
        bool FullTextSearchable { get; }

        /// <summary>
        /// List of classes or aspects that extend this class.<br/>
        /// Shortcut for <c>GetProperty(OdmaCommonNames.PROPERTY_SUBCLASSES).GetReferenceEnumerable()</c> or <c>GetProperty(OdmaCommonNames.PROPERTY_SUBCLASSES).Value</c>.
        /// 
        /// Property opendma:SubClasses: Reference to Class (opendma)
        /// [MultiValue] [ReadOnly] [Optional]
        /// The value of the `opendma:SubClasses` property is exactly the set of valid class objects or valid aspect objects whose `opendma:SuperClass` property contains a reference to this class info object
        /// </summary>
        IEnumerable<IOdmaClass> SubClasses { get; }

        /// <summary>
        /// The qualified name of this class.
        /// A convenience shortcut to getting the name and namespace separately
        /// </summary>
        /// <returns>the qualified name of this class.</returns>
        OdmaQName QName { get; }

    }

}
