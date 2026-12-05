using System.Collections.Generic;
using UnityEngine;
using Vexora.Bots;
using Vexora.Combat;

namespace Vexora.Match
{
    public sealed class ArenaSceneBootstrap : MonoBehaviour
    {
        private void Start() { BuildArena(); }

        private void BuildArena()
        {
            RenderSettings.ambientLight = new Color(0.35f, 0.38f, 0.48f);
            CreateBlock("Пол арены", new Vector3(0, -0.5f, 0), new Vector3(24, 1, 24), new Color(0.075f, 0.085f, 0.13f));
            CreateBlock("Северная стена", new Vector3(0, 1, 12), new Vector3(24, 2, 0.6f), Color.gray);
            CreateBlock("Южная стена", new Vector3(0, 1, -12), new Vector3(24, 2, 0.6f), Color.gray);
            CreateBlock("Западная стена", new Vector3(-12, 1, 0), new Vector3(0.6f, 2, 24), Color.gray);
            CreateBlock("Восточная стена", new Vector3(12, 1, 0), new Vector3(0.6f, 2, 24), Color.gray);
            CreateBlock("Укрытие A", new Vector3(-3, 0.8f, 1), new Vector3(2.2f, 1.6f, 2.2f), new Color(0.1f, 0.45f, 0.55f));
            CreateBlock("Укрытие B", new Vector3(3, 0.8f, -1), new Vector3(2.2f, 1.6f, 2.2f), new Color(0.55f, 0.16f, 0.36f));
            CreateBlock("Укрытие C", new Vector3(0, 0.65f, 5), new Vector3(3, 1.3f, 1.2f), new Color(0.22f, 0.24f, 0.38f));

            GameObject lightObject = new GameObject("Свет арены");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional; light.intensity = 1.25f;
            lightObject.transform.rotation = Quaternion.Euler(50, -30, 0);

            GameObject cameraObject = new GameObject("Камера арены");
            Camera cam = cameraObject.AddComponent<Camera>();
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0, 19, -17);
            cameraObject.transform.rotation = Quaternion.Euler(48, 0, 0);
            cam.fieldOfView = 48;

            List<Health> blue = new List<Health>();
            List<Health> red = new List<Health>();
            GameObject player = CreateFighter("NYX", new Vector3(-7, 0.1f, 0), new Color(0.12f, 0.75f, 1f));
            blue.Add(player.GetComponent<Health>());
            blue.Add(CreateFighter("BRONT", new Vector3(-8, 0.1f, 2), new Color(0.12f, 0.55f, 0.9f)).GetComponent<Health>());
            blue.Add(CreateFighter("MIRA", new Vector3(-8, 0.1f, -2), new Color(0.25f, 0.85f, 0.8f)).GetComponent<Health>());
            red.Add(CreateBot("KIRA", new Vector3(7, 0.1f, 0), player.transform).GetComponent<Health>());
            red.Add(CreateBot("VOID", new Vector3(8, 0.1f, 2), player.transform).GetComponent<Health>());
            red.Add(CreateBot("ROOK", new Vector3(8, 0.1f, -2), player.transform).GetComponent<Health>());
            ArenaRuntimeController controller = gameObject.AddComponent<ArenaRuntimeController>();
            controller.Setup(player.GetComponent<CharacterController>(), player.GetComponent<Health>(), blue, red);
        }

        private GameObject CreateFighter(string fighterName, Vector3 position, Color color)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = fighterName; go.transform.position = position; go.GetComponent<Renderer>().material.color = color;
            Destroy(go.GetComponent<Collider>());
            go.AddComponent<CharacterController>();
            go.AddComponent<Health>();
            return go;
        }

        private GameObject CreateBot(string fighterName, Vector3 position, Transform target)
        {
            GameObject go = CreateFighter(fighterName, position, new Color(1f, 0.25f, 0.3f));
            go.AddComponent<ArenaBot>().Initialize(target);
            return go;
        }

        private void CreateBlock(string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name; go.transform.position = position; go.transform.localScale = scale;
            go.GetComponent<Renderer>().material.color = color;
        }
    }
}