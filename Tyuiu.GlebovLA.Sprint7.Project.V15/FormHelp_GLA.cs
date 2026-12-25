namespace Tyuiu.GlebovLA.Sprint7.Project.V15;

public class FormHelp_GLA : Form
{
    public FormHelp_GLA(bool about)
    {
        Name = "FormHelp_GLA";
        Text = about ? "О программе" : "Руководство пользователя";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(635,about ? 250 : 485);
        MinimumSize = new Size(380,245);
        Padding = new Padding(16);
        var textBoxGuide_GLA = new TextBox {
            Name="textBoxGuide_GLA",Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,
            BorderStyle=BorderStyle.None,ScrollBars=ScrollBars.Vertical,Font=new Font("Segoe UI",11),
            Text = about ? "Реестр договоров   •   Версия 1.0\r\n\r\nУчёт договоров и занятости сотрудников организации.\r\n\r\nГлебов Л. А.   •   ТИУ   •   Спринт 7   •   Вариант 15\r\nWindows Forms, .NET 8. Данные хранятся в CSV."
            : string.Join("\r\n\r\n",new[]{
                "1. При запуске открывается учебный пример. Нажмите Ctrl+N для нового реестра или Ctrl+O для открытия своего CSV.",
                "2. Нажмите Ctrl+D, заполните шифр, организацию, вид, сумму и даты. Свой вид можно вписать вручную.",
                "3. Для назначения сотрудника нажмите «+ Сотрудник». Введите номер, ФИО, должность, оклад и даты работы в пределах договора. Нажмите «Применить».",
                "4. Выберите договор для просмотра сотрудников. F2 открывает карточку, Ctrl+Delete удаляет договор после подтверждения.",
                "5. Ctrl+F переводит курсор в поиск. Фильтры по виду и статусу действуют вместе. Ctrl+R сбрасывает фильтры. Щелчок по заголовку меняет сортировку.",
                "6. Ctrl+2 показывает статистику по видимым договорам. Ctrl+1 возвращает к списку. Статус зависит от сегодняшней даты.",
                "7. Ctrl+S сохраняет весь реестр. Ctrl+Shift+S создаёт копию. Для продолжения работы откройте сохранённый CSV через Ctrl+O." })
        };
        var buttonClose_GLA = new Button { Name="buttonClose_GLA",Text="Закрыть",Dock=DockStyle.Bottom,
            Height=38,DialogResult=DialogResult.OK };
        Controls.Add(textBoxGuide_GLA);
        Controls.Add(buttonClose_GLA);
        AcceptButton = CancelButton = buttonClose_GLA;
    }
}
