using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DBEnum;

namespace TammMobile.Contracts
{
    public enum FileTypesTags
    {
        Extensions,
        FileDialogFilter,
    }

    [Flags]
    public enum FileTypes
    {
        [DBTaggedDescription("Extensions", "")]
        [DBTaggedDescription("FileDialogFilter", "All Files (*.*)|*.*")]
        [DBTags("FileDialogFilter, Extensions")]
        [DBDescription("")]
        [DBValue("")]
        AllFiles,
        [DBTaggedDescription("Extensions", ".pdf")]
        [DBTaggedDescription("FileDialogFilter", "PDF Files (*.pdf)|*.pdf")]
        [DBTags("FileDialogFilter, Extensions")]
        [DBDescription("PDF Files")]
        [DBValue("PDF")]
        PDF,
        [DBTaggedDescription("Extensions", ".txt")]
        [DBTaggedDescription("FileDialogFilter", "Plain Text Files (*.txt)|*.txt")]
        [DBTags("FileDialogFilter, Extensions")]
        [DBDescription("Plain Text Files")]
        [DBValue("TXT")]
        TXT,
        [DBTaggedDescription("Extensions", ".doc,.docx")]
        [DBTaggedDescription("FileDialogFilter", "Word Files (*.doc; *.docx)|*.doc; *.docx")]
        [DBTags("FileDialogFilter, Extensions")]
        [DBDescription("Word Documents")]
        [DBValue("DOC")]
        DOC,
        [DBTaggedDescription("Extensions", ".xls,.xlsx")]
        [DBTaggedDescription("FileDialogFilter", "Excel Files (*.xls; *.xlsx)|*.xls; *.xlsx")]
        [DBTags("FileDialogFilter, Extensions")]
        [DBDescription("Excel Files")]
        [DBValue("XLS")]
        XLS,
        [DBTaggedDescription("Extensions", ".bmp,.jpg,.jpeg,.gif,.png,.tiff,.wmf")]
        [DBTaggedDescription("FileDialogFilter", "Image Files(*.bmp;*.jpg;*.jpeg;*.gif;*.png;*.tiff;*.wmf)|*.bmp;*.jpg;*.jpeg;*.gif;*.png;*.tiff;*.wmf")]
        [DBTags("FileDialogFilter, Extensions")]
        [DBDescription("Images")]
        [DBValue("JPG")]
        JPG,
        [DBTaggedDescription("Extensions", ".wmv")]
        [DBTaggedDescription("FileDialogFilter", "Video Files (*.wmv)|*.wmv")]
        [DBTags("FileDialogFilter, Extensions")]
        [DBDescription("Video Files")]
        [DBValue("WMV")]
        WMV,
        [DBTaggedDescription("Extensions", ".wav,.3gpp,.3gp")]
        [DBTaggedDescription("FileDialogFilter", "Sound Files (*.wav;*.3gpp;*.3gp)|*.wav;*.3gpp;*.3gp")]
        [DBTags("FileDialogFilter, Extensions")]
        [DBDescription("Sound Files")]
        [DBValue("WAV")]
        WAV,
        [DBTaggedDescription("Extensions", ".xml,.xaml,.xslt")]
        [DBTaggedDescription("FileDialogFilter", "XML Files (*.xml;*.xaml;*.xslt)|*.xml;*.xaml;*.xslt")]
        [DBTags("FileDialogFilter, Extensions")]
        [DBDescription("XML Files")]
        [DBValue("XML")]
        XML,
        [DBTaggedDescription("Extensions", ".exe")]
        [DBTaggedDescription("FileDialogFilter", "Executables Files (*.exe)|*.exe")]
        [DBTags("FileDialogFilter, Extensions")]
        [DBDescription("Executables Files")]
        [DBValue("EXE")]
        EXE

    }
}
