using UnityEngine;

public abstract class LabPanel : MonoBehaviour
{
    private const int MaxMessages = 8;
    private readonly System.Collections.Generic.Queue<string> messages = new();
    protected abstract string Title { get; }
    protected abstract void DrawActions();

    protected void Record(string message)
    {
        if (messages.Count == MaxMessages)
            messages.Dequeue();

        messages.Enqueue(message);
        Debug.Log(message);
    }

    protected bool Pressed(KeyCode key)
    {
        Event current = Event.current;
        if (current.type != EventType.KeyDown || current.keyCode != key)
            return false;

        current.Use();
        return true;
    }

    private void OnGUI()
    {
        int width = Mathf.Min(Screen.width - 24, 425);
        if (width < 100 || Screen.height < 100)
            return;

        GUILayout.BeginArea(new Rect(12, 12, width, Screen.height - 24));
        GUILayout.BeginVertical(GUI.skin.box);
        GUILayout.Label(Title);
        DrawActions();
        foreach (string message in messages)
            GUILayout.Label(message);
        GUILayout.EndVertical();
        GUILayout.EndArea();
    }
}

