using ImGuiNET;

namespace igCauldron3
{
    public class CopyObjectFrame : Frame
    {
        private string _name = "";
        private Action<string>? _callback;

        public CopyObjectFrame(Window wnd, Action<string> callback, string defaultName) : base(wnd)
        {
            if (wnd == null) throw new ArgumentNullException(nameof(wnd));
            if (callback == null) throw new ArgumentNullException(nameof(callback));
            if(defaultName == null) throw new ArgumentNullException(nameof(defaultName));
            _callback = callback;
            _name = defaultName + "_copy";
        }

        public override void Render()
        {
            ImGui.Begin("Copy Object", ImGuiWindowFlags.NoDocking);

            bool nameErrored = string.IsNullOrWhiteSpace(_name);

            ImGui.Text("Name");
            ImGui.SameLine();

            if (nameErrored)
                ImGui.PushStyleColor(ImGuiCol.FrameBg, Styles._errorBg);

            ImGui.InputText("##Name", ref _name, 0x100);

            if (nameErrored)
                ImGui.PopStyleColor();

            if (ImGui.Button("Create") && !nameErrored)
            {
                _callback?.Invoke(_name);
                Close();
            }

            ImGui.SameLine();

            if (ImGui.Button("Close"))
                Close();

            ImGui.End();
        }
    }
}
