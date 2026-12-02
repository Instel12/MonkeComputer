namespace MonkeComputer
{
    public class MonkePage
    {
        public virtual string Name { get; set; }
        public virtual void OnPageSet() { }
        public virtual void OnPageUpdate() { }
        public virtual void KeyPressed(string Key) { }
    }
}
