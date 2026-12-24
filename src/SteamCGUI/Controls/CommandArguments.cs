using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms.Design;
using SteamCGUI.Models;

namespace SteamCGUI.Controls;

public sealed class CommandArguments(CommandDefinition command) : CustomTypeDescriptor
{
    public Dictionary<string, string> Values { get; } = command.Parameters
        .Where(parameter => parameter.Default is not null)
        .ToDictionary(parameter => parameter.Name, parameter => parameter.Default!);

    public override PropertyDescriptorCollection GetProperties() => GetProperties(null);

    public override PropertyDescriptorCollection GetProperties(Attribute[]? attributes) =>
        new([.. command.Parameters.Select(parameter => new ArgumentDescriptor(parameter, CreateAttributes(parameter)))]);

    public override object GetPropertyOwner(PropertyDescriptor? descriptor) => this;

    private static Attribute[] CreateAttributes(CommandParameter parameter)
    {
        var attributes = new List<Attribute>
        {
            new CategoryAttribute(parameter.Optional ? "Optional arguments" : "Arguments"),
            new DescriptionAttribute(parameter.Flag is null ? parameter.Name : $"{parameter.Name} ({parameter.Flag})"),
            new RefreshPropertiesAttribute(RefreshProperties.None)
        };
        switch (parameter.Type)
        {
            case ParameterType.File:
                attributes.Add(new EditorAttribute(typeof(OpenPathEditor), typeof(UITypeEditor)));
                break;
            case ParameterType.Save:
                attributes.Add(new EditorAttribute(typeof(SavePathEditor), typeof(UITypeEditor)));
                break;
            case ParameterType.Folder:
                attributes.Add(new EditorAttribute(typeof(FolderNameEditor), typeof(UITypeEditor)));
                break;
            case ParameterType.Secret:
                attributes.Add(new PasswordPropertyTextAttribute(true));
                break;
            case ParameterType.Choice:
                attributes.Add(new TypeConverterAttribute(typeof(ChoiceConverter)));
                break;
        }

        return [.. attributes];
    }

    private sealed class ArgumentDescriptor(CommandParameter parameter, Attribute[] attributes) : PropertyDescriptor(parameter.Name, attributes)
    {
        internal IReadOnlyList<string> Choices => parameter.Choices;

        public override Type ComponentType => typeof(CommandArguments);

        public override bool IsReadOnly => false;

        public override Type PropertyType => parameter.Type == ParameterType.Switch ? typeof(bool) : typeof(string);

        public override bool CanResetValue(object component) => ShouldSerializeValue(component);

        public override object GetValue(object? component)
        {
            var value = ((CommandArguments)component!).Values.GetValueOrDefault(parameter.Name, "");
            return parameter.Type == ParameterType.Switch ? value == bool.TrueString : value;
        }

        public override void ResetValue(object component) => SetValue(component, parameter.Default);

        public override void SetValue(object? component, object? value)
        {
            ((CommandArguments)component!).Values[parameter.Name] = value?.ToString() ?? "";
            OnValueChanged(component, EventArgs.Empty);
        }

        public override bool ShouldSerializeValue(object component) =>
            ((CommandArguments)component).Values.GetValueOrDefault(parameter.Name, "") != (parameter.Default ?? "");
    }

    private sealed class ChoiceConverter : StringConverter
    {
        public override bool GetStandardValuesSupported(ITypeDescriptorContext? context) => true;

        public override bool GetStandardValuesExclusive(ITypeDescriptorContext? context) => true;

        public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext? context) =>
            new(context?.PropertyDescriptor is ArgumentDescriptor descriptor
                ? (string[])["", .. descriptor.Choices]
                : []);
    }

    private sealed class OpenPathEditor : FileNameEditor
    {
        protected override void InitializeDialog(OpenFileDialog openFileDialog) => openFileDialog.Filter = "All files (*.*)|*.*";
    }

    private sealed class SavePathEditor : UITypeEditor
    {
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext? context) => UITypeEditorEditStyle.Modal;

        public override object? EditValue(ITypeDescriptorContext? context, IServiceProvider provider, object? value)
        {
            using var dialog = new SaveFileDialog { Filter = "All files (*.*)|*.*" };
            return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : value;
        }
    }
}
