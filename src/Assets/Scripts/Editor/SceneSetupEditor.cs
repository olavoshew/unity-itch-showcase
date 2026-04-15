using UnityEngine;
using UnityEditor;
using CounterweightPipeline.Building;
using CounterweightPipeline.Slime;
using CounterweightPipeline.Physics;

namespace CounterweightPipeline.Editor
{
    /// <summary>
    /// Editor menu that builds the entire demo scene and all prefabs from code.
    /// Run via menu: Counterweight Pipeline > Setup Scene + Prefabs
    /// </summary>
    public static class SceneSetupEditor
    {
        [MenuItem("Counterweight Pipeline/1. Create Materials")]
        public static void CreateMaterials()
        {
            CreateFolder("Assets/Materials");

            CreateLitMaterial("Assets/Materials/M_Ground.mat",
                new Color(0.85f, 0.82f, 0.75f), 0.3f, 0f);

            CreateLitMaterial("Assets/Materials/M_Pipe.mat",
                new Color(0.6f, 0.65f, 0.7f), 0.4f, 0f);

            CreateLitMaterial("Assets/Materials/M_Slime.mat",
                new Color(0.2f, 1f, 0.3f), 0.8f, 2f);

            CreateLitMaterial("Assets/Materials/M_Goal.mat",
                new Color(1f, 0.8f, 0.2f), 0.6f, 0.5f);

            CreateLitMaterial("Assets/Materials/M_Support.mat",
                new Color(0.35f, 0.35f, 0.38f), 0.5f, 0f);

            CreateLitMaterial("Assets/Materials/M_GhostValid.mat",
                new Color(0.2f, 1f, 0.3f, 0.4f), 0.8f, 0f, true);

            CreateLitMaterial("Assets/Materials/M_GhostInvalid.mat",
                new Color(1f, 0.2f, 0.2f, 0.4f), 0.8f, 0f, true);

            CreateLitMaterial("Assets/Materials/M_Anchor.mat",
                new Color(0.9f, 0.6f, 0.1f), 0.3f, 0.3f);

            AssetDatabase.SaveAssets();
            Debug.Log("[Setup] Materials created in Assets/Materials/");
        }

        [MenuItem("Counterweight Pipeline/2. Create Prefabs")]
        public static void CreatePrefabs()
        {
            CreateFolder("Assets/Prefabs");
            CreateFolder("Assets/Prefabs/Pieces");

            Material pipeMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Pipe.mat");
            Material supportMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Support.mat");
            Material goalMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Goal.mat");
            Material slimeMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Slime.mat");

            CreateStraightPipePrefab(pipeMat);
            CreateElbowPipePrefab(pipeMat);
            CreateSupportStrutPrefab(supportMat);
            CreateSourceValvePrefab(pipeMat);
            CreateGoalTankPrefab(goalMat, slimeMat);

            AssetDatabase.SaveAssets();
            Debug.Log("[Setup] Prefabs created in Assets/Prefabs/Pieces/");
        }

        [MenuItem("Counterweight Pipeline/3. Setup Demo Scene")]
        public static void SetupDemoScene()
        {
            Material groundMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Ground.mat");
            Material anchorMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Anchor.mat");
            Material ghostValid = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_GhostValid.mat");
            Material ghostInvalid = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_GhostInvalid.mat");

            // Root containers
            var systemsRoot = new GameObject("--- SYSTEMS ---");
            var environmentRoot = new GameObject("--- ENVIRONMENT ---");
            var piecesRoot = new GameObject("--- PLACED PIECES ---");

            // Ground plane
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.position = new Vector3(0f, -0.5f, 0f);
            ground.transform.localScale = new Vector3(30f, 1f, 20f);
            ground.transform.parent = environmentRoot.transform;
            ground.layer = LayerMask.NameToLayer("Default");
            if (groundMat) ground.GetComponent<Renderer>().material = groundMat;
            ground.isStatic = true;

            // Platform for player
            var platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
            platform.name = "PlayerPlatform";
            platform.transform.position = new Vector3(0f, 0.1f, -5f);
            platform.transform.localScale = new Vector3(4f, 0.2f, 4f);
            platform.transform.parent = environmentRoot.transform;
            if (groundMat) platform.GetComponent<Renderer>().material = groundMat;
            platform.isStatic = true;

            // Anchor pillars (left, center-left, center-right, right)
            CreateAnchorPillar("AnchorLeft", new Vector3(-5f, 0f, 0f), 2f, anchorMat, environmentRoot.transform);
            CreateAnchorPillar("AnchorCenterLeft", new Vector3(-1.5f, 0f, 0f), 1.5f, anchorMat, environmentRoot.transform);
            CreateAnchorPillar("AnchorCenterRight", new Vector3(1.5f, 0f, 0f), 1.2f, anchorMat, environmentRoot.transform);
            CreateAnchorPillar("AnchorRight", new Vector3(5f, 0f, 0f), 2f, anchorMat, environmentRoot.transform);

            // Source valve (left side)
            var sourceValvePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Pieces/SourceValve.prefab");
            if (sourceValvePrefab)
            {
                var sourceValve = (GameObject)PrefabUtility.InstantiatePrefab(sourceValvePrefab);
                sourceValve.name = "SourceValve";
                sourceValve.transform.position = new Vector3(-6f, 2.1f, 0f);
                var valveRb = sourceValve.GetComponent<Rigidbody>();
                if (valveRb) valveRb.isKinematic = true;
            }

            // Goal tank (right side)
            var goalTankPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Pieces/GoalTank.prefab");
            if (goalTankPrefab)
            {
                var goalTankObj = (GameObject)PrefabUtility.InstantiatePrefab(goalTankPrefab);
                goalTankObj.name = "GoalTank";
                goalTankObj.transform.position = new Vector3(6f, 2.1f, 0f);
                var goalRb = goalTankObj.GetComponent<Rigidbody>();
                if (goalRb) goalRb.isKinematic = true;
            }

            // Player
            var player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 1.5f, -5f);
            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.3f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            player.AddComponent<Player.PlayerController>();
            player.AddComponent<Player.BuildInput>();

            var camObj = new GameObject("MainCamera");
            camObj.transform.parent = player.transform;
            camObj.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            camObj.tag = "MainCamera";
            var cam = camObj.AddComponent<Camera>();
            cam.fieldOfView = 70f;
            cam.nearClipPlane = 0.1f;
            camObj.AddComponent<AudioListener>();

            // Delete the default camera if it exists
            var defaultCam = GameObject.Find("Main Camera");
            if (defaultCam && defaultCam != camObj)
                Object.DestroyImmediate(defaultCam);

            // Systems
            var gameManager = new GameObject("GameManager");
            gameManager.transform.parent = systemsRoot.transform;
            gameManager.AddComponent<Core.GameManager>();

            var pipeNetwork = new GameObject("PipeNetwork");
            pipeNetwork.transform.parent = systemsRoot.transform;
            var pipeNetComp = pipeNetwork.AddComponent<PipeNetwork>();

            var slimeFlowMgr = new GameObject("SlimeFlowManager");
            slimeFlowMgr.transform.parent = systemsRoot.transform;
            var flowComp = slimeFlowMgr.AddComponent<SlimeFlowManager>();

            var buildSystem = new GameObject("BuildSystem");
            buildSystem.transform.parent = systemsRoot.transform;
            var buildComp = buildSystem.AddComponent<BuildSystem>();

            // Wire up BuildSystem references via SerializedObject
            var buildSO = new SerializedObject(buildComp);
            buildSO.FindProperty("pipeNetwork").objectReferenceValue = pipeNetComp;
            buildSO.FindProperty("piecesParent").objectReferenceValue = piecesRoot.transform;

            // Load prefabs for the piece array
            var straightPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Pieces/StraightPipeBeam.prefab");
            var elbowPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Pieces/ElbowPipeBeam.prefab");
            var supportPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Pieces/SupportStrut.prefab");

            var prefabsProp = buildSO.FindProperty("piecePrefabs");
            prefabsProp.arraySize = 3;
            prefabsProp.GetArrayElementAtIndex(0).objectReferenceValue = straightPrefab;
            prefabsProp.GetArrayElementAtIndex(1).objectReferenceValue = elbowPrefab;
            prefabsProp.GetArrayElementAtIndex(2).objectReferenceValue = supportPrefab;

            buildSO.FindProperty("ghostValidMaterial").objectReferenceValue = ghostValid;
            buildSO.FindProperty("ghostInvalidMaterial").objectReferenceValue = ghostInvalid;
            buildSO.ApplyModifiedProperties();

            // Wire up SlimeFlowManager
            var flowSO = new SerializedObject(flowComp);
            flowSO.FindProperty("pipeNetwork").objectReferenceValue = pipeNetComp;

            // Find valve and goal in scene
            var sourceValveComp = Object.FindFirstObjectByType<ValveInteractable>();
            var goalTankComp = Object.FindFirstObjectByType<GoalTank>();
            if (sourceValveComp)
                flowSO.FindProperty("sourceValve").objectReferenceValue = sourceValveComp;
            if (goalTankComp)
                flowSO.FindProperty("goalTank").objectReferenceValue = goalTankComp;
            flowSO.ApplyModifiedProperties();

            // Register source valve and goal tank in the pipe network
            if (sourceValveComp)
            {
                var sourcePiece = sourceValveComp.GetComponent<PieceDefinition>();
                if (sourcePiece) pipeNetComp.RegisterPiece(sourcePiece);
            }
            if (goalTankComp)
            {
                var goalPiece = goalTankComp.GetComponent<PieceDefinition>();
                if (goalPiece) pipeNetComp.RegisterPiece(goalPiece);
            }

            // UI
            var hudObj = new GameObject("HUD");
            hudObj.transform.parent = systemsRoot.transform;
            hudObj.AddComponent<UI.HUD>();

            var feedbackObj = new GameObject("SuccessFeedback");
            feedbackObj.transform.parent = systemsRoot.transform;
            feedbackObj.AddComponent<UI.SuccessFeedback>();

            // Lighting
            var existingLight = Object.FindFirstObjectByType<Light>();
            if (existingLight)
            {
                existingLight.color = new Color(1f, 0.96f, 0.9f);
                existingLight.intensity = 1.2f;
                existingLight.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                existingLight.shadows = LightShadows.Soft;
            }

            Debug.Log("[Setup] Demo scene built! Save the scene via File > Save Scene.");
        }

        // --- Prefab creation helpers ---

        private static void CreateStraightPipePrefab(Material mat)
        {
            var root = new GameObject("StraightPipeBeam");

            // Visual mesh: elongated box
            var visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visual.name = "Mesh";
            visual.transform.parent = root.transform;
            visual.transform.localScale = new Vector3(0.4f, 0.4f, 2f);
            if (mat) visual.GetComponent<Renderer>().sharedMaterial = mat;
            // Keep the collider on the visual mesh

            // Rigidbody
            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 1f;
            rb.linearDamping = 3f;
            rb.angularDamping = 3f;
            rb.isKinematic = true; // Becomes dynamic when placed
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            // Box collider on root for placement raycasts
            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(0.4f, 0.4f, 2f);

            // Remove collider from visual to avoid double-collider
            Object.DestroyImmediate(visual.GetComponent<Collider>());

            // Sockets at each end
            var socketA = CreateSocket("SocketA", root.transform, new Vector3(0f, 0f, -1f), Vector3.back);
            var socketB = CreateSocket("SocketB", root.transform, new Vector3(0f, 0f, 1f), Vector3.forward);

            // PieceDefinition
            var piece = root.AddComponent<PieceDefinition>();
            SetPieceFields(piece, Core.PieceType.StraightPipe, true, 1f, 5f);

            // SlimeSegment
            var segment = root.AddComponent<SlimeSegment>();
            SetRendererField(segment, visual.GetComponent<Renderer>());

            // WeightFromFill
            root.AddComponent<WeightFromFill>();

            // StructuralJointManager
            root.AddComponent<StructuralJointManager>();

            SavePrefab(root, "Assets/Prefabs/Pieces/StraightPipeBeam.prefab");
        }

        private static void CreateElbowPipePrefab(Material mat)
        {
            var root = new GameObject("ElbowPipeBeam");

            // Visual: two cubes forming an L
            var segA = GameObject.CreatePrimitive(PrimitiveType.Cube);
            segA.name = "MeshA";
            segA.transform.parent = root.transform;
            segA.transform.localPosition = new Vector3(0f, 0f, -0.5f);
            segA.transform.localScale = new Vector3(0.4f, 0.4f, 1f);
            if (mat) segA.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(segA.GetComponent<Collider>());

            var segB = GameObject.CreatePrimitive(PrimitiveType.Cube);
            segB.name = "MeshB";
            segB.transform.parent = root.transform;
            segB.transform.localPosition = new Vector3(0.5f, 0f, 0f);
            segB.transform.localScale = new Vector3(1f, 0.4f, 0.4f);
            if (mat) segB.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(segB.GetComponent<Collider>());

            // Corner fill
            var corner = GameObject.CreatePrimitive(PrimitiveType.Cube);
            corner.name = "Corner";
            corner.transform.parent = root.transform;
            corner.transform.localPosition = Vector3.zero;
            corner.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
            if (mat) corner.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(corner.GetComponent<Collider>());

            // Rigidbody
            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 1.2f;
            rb.linearDamping = 3f;
            rb.angularDamping = 3f;
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            // Compound collider
            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0.25f, 0f, -0.25f);
            col.size = new Vector3(1.4f, 0.4f, 1.4f);

            // Sockets
            CreateSocket("SocketA", root.transform, new Vector3(0f, 0f, -1f), Vector3.back);
            CreateSocket("SocketB", root.transform, new Vector3(1f, 0f, 0f), Vector3.right);

            // Components
            var piece = root.AddComponent<PieceDefinition>();
            SetPieceFields(piece, Core.PieceType.ElbowPipe, true, 1.2f, 5.5f);

            var segment = root.AddComponent<SlimeSegment>();
            SetRendererField(segment, segA.GetComponent<Renderer>());

            root.AddComponent<WeightFromFill>();
            root.AddComponent<StructuralJointManager>();

            SavePrefab(root, "Assets/Prefabs/Pieces/ElbowPipeBeam.prefab");
        }

        private static void CreateSupportStrutPrefab(Material mat)
        {
            var root = new GameObject("SupportStrut");

            var visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visual.name = "Mesh";
            visual.transform.parent = root.transform;
            visual.transform.localScale = new Vector3(0.25f, 0.25f, 1.8f);
            if (mat) visual.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(visual.GetComponent<Collider>());

            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 0.5f;
            rb.linearDamping = 5f;
            rb.angularDamping = 5f;
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(0.25f, 0.25f, 1.8f);

            // Sockets (structural only, no slime flow)
            CreateSocket("SocketA", root.transform, new Vector3(0f, 0f, -0.9f), Vector3.back);
            CreateSocket("SocketB", root.transform, new Vector3(0f, 0f, 0.9f), Vector3.forward);

            var piece = root.AddComponent<PieceDefinition>();
            SetPieceFields(piece, Core.PieceType.SupportStrut, false, 0.5f, 0.5f);

            root.AddComponent<StructuralJointManager>();

            SavePrefab(root, "Assets/Prefabs/Pieces/SupportStrut.prefab");
        }

        private static void CreateSourceValvePrefab(Material mat)
        {
            var root = new GameObject("SourceValve");

            // Base
            var baseObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseObj.name = "Base";
            baseObj.transform.parent = root.transform;
            baseObj.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
            if (mat) baseObj.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(baseObj.GetComponent<Collider>());

            // Handle
            var handle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            handle.name = "Handle";
            handle.transform.parent = root.transform;
            handle.transform.localPosition = new Vector3(0f, 0.4f, 0f);
            handle.transform.localScale = new Vector3(0.5f, 0.1f, 0.1f);
            Object.DestroyImmediate(handle.GetComponent<Collider>());

            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 10f;
            rb.isKinematic = true;

            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(0.6f, 1f, 0.6f);

            // Output socket (flow comes out to the right)
            CreateSocket("SocketOut", root.transform, new Vector3(0f, 0f, 0.4f), Vector3.forward,
                SocketDirection.Out);

            var piece = root.AddComponent<PieceDefinition>();
            SetPieceFields(piece, Core.PieceType.StraightPipe, true, 10f, 10f);

            var segment = root.AddComponent<SlimeSegment>();
            SetRendererField(segment, baseObj.GetComponent<Renderer>());

            var valve = root.AddComponent<ValveInteractable>();
            var valveSO = new SerializedObject(valve);
            valveSO.FindProperty("handleTransform").objectReferenceValue = handle.transform;
            valveSO.FindProperty("sourcePiece").objectReferenceValue = piece;
            valveSO.ApplyModifiedProperties();

            SavePrefab(root, "Assets/Prefabs/Pieces/SourceValve.prefab");
        }

        private static void CreateGoalTankPrefab(Material goalMat, Material slimeMat)
        {
            var root = new GameObject("GoalTank");

            // Tank body (hollow box)
            var tank = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tank.name = "TankBody";
            tank.transform.parent = root.transform;
            tank.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
            if (goalMat) tank.GetComponent<Renderer>().sharedMaterial = goalMat;
            Object.DestroyImmediate(tank.GetComponent<Collider>());

            // Fill mesh (scales up as tank fills)
            var fill = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fill.name = "FillMesh";
            fill.transform.parent = root.transform;
            fill.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            fill.transform.localScale = new Vector3(1f, 0.01f, 1f);
            if (slimeMat) fill.GetComponent<Renderer>().sharedMaterial = slimeMat;
            Object.DestroyImmediate(fill.GetComponent<Collider>());

            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 10f;
            rb.isKinematic = true;

            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(1.2f, 1.2f, 1.2f);

            // Input socket (flow comes in from the left)
            CreateSocket("SocketIn", root.transform, new Vector3(0f, 0f, -0.7f), Vector3.back,
                SocketDirection.In);

            var piece = root.AddComponent<PieceDefinition>();
            SetPieceFields(piece, Core.PieceType.StraightPipe, true, 10f, 10f);

            var goalTank = root.AddComponent<GoalTank>();
            var goalSO = new SerializedObject(goalTank);
            goalSO.FindProperty("fillMesh").objectReferenceValue = fill.transform;
            goalSO.FindProperty("fillRenderer").objectReferenceValue = fill.GetComponent<Renderer>();
            goalSO.FindProperty("maxFillScaleY").floatValue = 1f;
            goalSO.ApplyModifiedProperties();

            SavePrefab(root, "Assets/Prefabs/Pieces/GoalTank.prefab");
        }

        // --- Utility ---

        private static GameObject CreateSocket(string name, Transform parent, Vector3 localPos,
            Vector3 forward, SocketDirection dir = SocketDirection.Bidirectional)
        {
            var socket = new GameObject(name);
            socket.transform.parent = parent;
            socket.transform.localPosition = localPos;
            socket.transform.localRotation = Quaternion.LookRotation(forward, Vector3.up);
            var comp = socket.AddComponent<ConnectionSocket>();

            var so = new SerializedObject(comp);
            so.FindProperty("direction").enumValueIndex = (int)dir;
            so.ApplyModifiedProperties();

            return socket;
        }

        private static void SetPieceFields(PieceDefinition piece, Core.PieceType type,
            bool canCarrySlime, float emptyMass, float fullMass)
        {
            var so = new SerializedObject(piece);
            so.FindProperty("pieceType").enumValueIndex = (int)type;
            so.FindProperty("canCarrySlime").boolValue = canCarrySlime;
            so.FindProperty("emptyMass").floatValue = emptyMass;
            so.FindProperty("fullMass").floatValue = fullMass;
            so.FindProperty("capacity").floatValue = 1f;
            so.ApplyModifiedProperties();
        }

        private static void SetRendererField(SlimeSegment segment, Renderer renderer)
        {
            var so = new SerializedObject(segment);
            so.FindProperty("pipeRenderer").objectReferenceValue = renderer;
            so.ApplyModifiedProperties();
        }

        private static void CreateAnchorPillar(string name, Vector3 position, float height,
            Material mat, Transform parent)
        {
            var pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pillar.name = name;
            pillar.transform.position = position + new Vector3(0f, height * 0.5f, 0f);
            pillar.transform.localScale = new Vector3(0.8f, height, 0.8f);
            pillar.transform.parent = parent;
            if (mat) pillar.GetComponent<Renderer>().sharedMaterial = mat;
            pillar.isStatic = true;

            // Top surface for placing pieces
            var top = GameObject.CreatePrimitive(PrimitiveType.Cube);
            top.name = name + "_Top";
            top.transform.position = position + new Vector3(0f, height + 0.05f, 0f);
            top.transform.localScale = new Vector3(1.2f, 0.1f, 1.2f);
            top.transform.parent = parent;
            if (mat) top.GetComponent<Renderer>().sharedMaterial = mat;
            top.isStatic = true;
        }

        private static void CreateFolder(string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                string parentFolder = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
                string newFolder = System.IO.Path.GetFileName(path);
                AssetDatabase.CreateFolder(parentFolder, newFolder);
            }
        }

        private static void CreateLitMaterial(string path, Color color, float smoothness,
            float emissionIntensity, bool transparent = false)
        {
            // Find URP Lit shader
            Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
            if (litShader == null)
                litShader = Shader.Find("Standard"); // Fallback

            var mat = new Material(litShader);
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", smoothness);

            if (emissionIntensity > 0f)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * emissionIntensity);
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }

            if (transparent)
            {
                mat.SetFloat("_Surface", 1f); // Transparent
                mat.SetFloat("_Blend", 0f); // Alpha
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.renderQueue = 3000;
            }

            AssetDatabase.CreateAsset(mat, path);
        }

        private static void SavePrefab(GameObject obj, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(obj, path);
            Object.DestroyImmediate(obj);
        }
    }
}
