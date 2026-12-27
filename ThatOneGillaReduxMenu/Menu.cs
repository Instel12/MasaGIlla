using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Random = UnityEngine.Random;
using Fusion;
using GorillaLocomotion;
using UnityEngine;

namespace MasaGilla
{
    public class Menu : MonoBehaviour
    {
        void Awake()
        {
            AssetBundle bundle = LoadBundle("MasaGilla.font");
            font = bundle.LoadAsset<Font>("Minecraft");
        }

        private Font font;

        public static AssetBundle LoadBundle(string path)
        {
            Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(path);
            AssetBundle bundle = AssetBundle.LoadFromStream(stream);
            stream.Close();

            return bundle;
        }

        public static List<string> EnabledMods = new List<string>();
        Rect Window = new Rect(5, 5, 350, 400);

        void OnGUI()
        {
            GUI.skin.font = font;
            GUI.skin.label.alignment = TextAnchor.MiddleCenter;
            GUI.backgroundColor = new Color(0.5f, 0, 0);

            Window = GUI.Window(0, Window, DrawWindow, PluginInfo.Name + $" <color=grey>[<color=yellow>v{PluginInfo.Version}</color>]</color>");
        }

        Vector2 Scroll = Vector2.zero;
        void DrawWindow(int idkwhatthisdoes)
        {
            GUI.DragWindow(new Rect(0, 0, Window.width, 20));
            Scroll = GUILayout.BeginScrollView(Scroll);

            GUILayout.Label("Movement");
            CreateButton("Long Arms");

            GUILayout.Label("Rig");
            CreateButton("Rainbow Player");
            CreateButton("Color Spaz");
            CreateButton("Menu Name Cycle");

            GUILayout.Label("Spawnables");
            CreateButton("Change Selected Item", GillaSpawnables.Get().Items[SelectedItem].name.Replace("Gilla_Item_", ""));
            CreateButton("Spam Selected Item");
            CreateButton("Random Item Spam");
            CreateButton("Create Black Hole");
            CreateButton("Crystal Spam");

            GUILayout.Label("Progression"); // i guess thats what you call it
            CreateButton("Max Level");
            CreateButton("Level Spaz");
            CreateButton("Max Bolts");

            GUILayout.Label("Morph");
            CreateButton("Change Selected Monster", MonsterCatalog.Get().monsters[SelectedMonster].name);
            CreateButton("Become Selected Monster");
            CreateButton("Become Gilla");

            GUILayout.EndScrollView();
        }

        void CreateButton(string title, string note = null)
        {
            GUI.backgroundColor = EnabledMods.Contains(title) ? Color.red : Color.black;
            string buttonText = note == null ? title : $"{title} <color=grey>[<color=yellow>{note}</color>]</color>";
            if (GUILayout.Button(buttonText))
            {
                if (EnabledMods.Contains(title)) EnabledMods.Remove(title);
                else EnabledMods.Add(title);
            }
        }

        private int SelectedItem = 0;
        private int SelectedMonster = 0;

        void Update()
        {
            if (EnabledMods.Contains("Long Arms"))
            {
                Player.Instance.transform.localScale = Vector3.one * 1.5f;
            }
            else
            {
                Player.Instance.transform.localScale = Vector3.one;
            }

            if (EnabledMods.Contains("Rainbow Player")) SetColor(Color.HSVToRGB(Time.time / 5 % 1f, 1f, 1f));
            if (EnabledMods.Contains("Color Spaz")) SetColor(new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f)));
            if (EnabledMods.Contains("Menu Name Cycle"))
            {
                if (Time.time % 2 < 1) GillaName.SetAccount("MasaGR Menu");
                else GillaName.SetAccount(".gg/PgMkfrMGK");
            }
            if (EnabledMods.Contains("Random Item Spam")) SpawnItem(Random.Range(0, GillaSpawnables.Get().Items.Length), Player.Instance.transform.position + Player.Instance.transform.up * 0.1f, Quaternion.identity);
            if (EnabledMods.Contains("Create Black Hole"))
            {
                PocketBlackHole.Open(NetworkApe.Local, Player.Instance.transform.position + Player.Instance.transform.up * 0.1f);
                EnabledMods.Remove("Create Black Hole");
            }
            if (EnabledMods.Contains("Change Selected Item"))
            {
                SelectedItem++;
                if (SelectedItem >= GillaSpawnables.Get().Items.Length) SelectedItem = 0;
                EnabledMods.Remove("Change Selected Item");
            }
            if (EnabledMods.Contains("Spam Selected Item"))
            {
                SpawnItem(SelectedItem, Player.Instance.transform.position + Player.Instance.transform.up * 0.1f, Quaternion.identity);
            }
            if (EnabledMods.Contains("Max Level"))
            {
                GillaLevel.Adopt(int.MaxValue);
                EnabledMods.Remove("Max Level");
            }
            if (EnabledMods.Contains("Level Spaz"))
            {
                GillaLevel.Adopt(Random.Range(0, 6000));
            }
            if (EnabledMods.Contains("Max Bolts"))
            {
                Coins.Adopt(int.MaxValue, null, int.MaxValue);
                EnabledMods.Remove("Max Bolts");
            }
            if (EnabledMods.Contains("Crystal Spam"))
            {
                int index = Array.FindIndex(GillaItemDirector.Instance.kinds, kind => kind.prefab.name == "Gilla_Item_Crystal");

                GillaItemDirector.Instance.kinds[index].prefab.TryGetComponent<NetworkObject>(out NetworkObject component);
                NetworkRunner.Instances[0].Spawn(component, Player.Instance.transform.position + Player.Instance.transform.up, Quaternion.identity);
            }
            if (EnabledMods.Contains("Become Gilla"))
            {
                MonsterPlayer.Local.Become(0);
                EnabledMods.Remove("Become Gilla");
            }
            if (EnabledMods.Contains("Change Selected Monster"))
            {
                SelectedMonster++;
                if (SelectedMonster >= MonsterCatalog.Get().monsters.Length) SelectedMonster = 0;
                EnabledMods.Remove("Change Selected Monster");
            }
            if (EnabledMods.Contains("Become Selected Monster"))
            {
                MonsterPlayer.Local.Become(SelectedMonster);
                EnabledMods.Remove("Become Selected Monster");
            }

        }

        void SetColor(Color color)
        {
            int r = Mathf.RoundToInt(color.r * 9f);
            int g = Mathf.RoundToInt(color.g * 9f);
            int b = Mathf.RoundToInt(color.b * 9f);

            int code = r * 100 + g * 10 + b;

            GillaComputer.Adopt(code);
        }

        GameObject SpawnItem(int index, Vector3 position, Quaternion rotation)
        {
            GillaSpawnables.Get().Items[index].gameObject.TryGetComponent<NetworkObject>(out NetworkObject component);
            return NetworkRunner.Instances[0].Spawn(component, position, rotation).gameObject;
        }
    }
}
