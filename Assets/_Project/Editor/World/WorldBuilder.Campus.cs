using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace CampusLockdown.EditorTools
{
    public static partial class WorldBuilder
    {
        static Material limestone, portalGrey, campusWhite, creamFrame, campusGlazing, redMasonry;
        static Material libraryTimber, libraryCeiling, libraryPlaster, libraryPanel;

        static void PrepareCampusMaterials()
        {
            limestone = Material("CampusLimestone", "DAD0BA");
            var joints = Texture("LimestoneJoints", (x, y, n) =>
                x % 64 == 0 || y % 32 == 0 ? 0.68f : 0.91f + 0.08f * n);
            Surface(limestone, joints, 4, 3, 0.14f);
            portalGrey = Material("CampusPortal", "7E8892");
            campusWhite = Material("CampusWhite", "E3E5E3");
            creamFrame = Material("CampusWindowFrame", "E4D6BA");
            campusGlazing = Material("CampusGlazing", "264B6C", "102744");
            redMasonry = Material("CampusRedBrick", "AD5236");
            Surface(redMasonry, (Texture2D)brick.mainTexture, 14, 7, 0.13f);

            libraryTimber = Material("LibraryTimber", "E1B76E");
            Surface(libraryTimber, (Texture2D)wood.mainTexture, 1, 2, 0.28f);
            libraryPlaster = Material("LibraryPlaster", "E0D9CA");
            libraryPanel = Material("LibraryLightPanel", "FFF3D9");
            libraryPanel.shader = Shader.Find("Universal Render Pipeline/Unlit");
            libraryCeiling = Material("LibraryCeilingGrid", "D7DADD");
            var tiles = Texture("CeilingGrid", (x, y, n) => x < 3 || y < 3 ? 0.46f : 0.93f + 0.04f * n);
            Surface(libraryCeiling, tiles, 24, 18, 0.45f);
        }

        static Transform CampusBlock(Transform ground, string name, float x, Material facade, Material coping)
        {
            var block = Group(ground, name, new Vector3(x, 0, -7.9f));
            Box(block, "Building", new Vector3(0, 3.05f, 0), new Vector3(11.5f, 6.1f, 8.2f), facade);
            Box(block, "Roof", new Vector3(0, 6.19f, 0), new Vector3(11.75f, 0.22f, 8.45f), coping);
            Box(block, "Awning", new Vector3(0, 2.75f, 4.64f), new Vector3(2.6f, 0.16f, 1.2f), coping);
            return block;
        }

        static void CampusWindows(Transform face, Vector3 at, float width, float height,
            int panes, Material frame, Material pane)
        {
            Box(face, "Window Frame", at, new Vector3(width + 0.16f, height + 0.16f, 0.09f), frame, false);
            Box(face, "Glazing", at + Vector3.forward * 0.055f, new Vector3(width, height, 0.034f), pane, false);
            for (int i = 1; i < panes; i++)
                Box(face, "Mullion", at + new Vector3(width * (i / (float)panes - 0.5f), 0, 0.077f),
                    new Vector3(0.046f, height, 0.032f), frame, false);
        }

        static void AcademicBlock(Transform ground)
        {
            var block = CampusBlock(ground, "Academic Block", -12f, limestone, creamFrame);
            foreach (float side in new[] { -1f, 1f })
            {
                CampusWindows(block, new Vector3(side * 4.03f, 5.04f, 4.14f), 3.12f, 0.9f, 3, creamFrame, campusGlazing);
                CampusWindows(block, new Vector3(side * 4.03f, 2.0f, 4.14f), 2.4f, 1.16f, 2, portalGrey, campusGlazing);
                Box(block, "Portal Pier", new Vector3(side * 1.79f, 2.32f, 4.36f),
                    new Vector3(0.67f, 4.64f, 0.6f), portalGrey, false);
            }
            var lawnFace = Group(block, "Courtyard Elevation", new Vector3(5.75f, 0, 0), 90);
            CampusWindows(lawnFace, new Vector3(0, 5.04f, 0.04f), 6.62f, 0.9f, 5, creamFrame, campusGlazing);
            CampusWindows(lawnFace, new Vector3(0, 1.96f, 0.04f), 5.92f, 1.13f, 3, portalGrey, campusGlazing);

            Box(block, "Portal Header", new Vector3(0, 5.0f, 4.36f), new Vector3(4.25f, 1.48f, 0.6f), portalGrey, false);
            Box(block, "Portal Coping", new Vector3(0, 5.77f, 4.38f), new Vector3(4.46f, 0.13f, 0.72f), creamFrame, false);
            CampusWindows(block, new Vector3(0, 3.58f, 4.14f), 2.9f, 1.18f, 4, creamFrame, campusGlazing);
            CampusWindows(block, new Vector3(0, 1.21f, 4.17f), 2.86f, 2.42f, 4, creamFrame, campusGlazing);
            Box(block, "Stone Steps", new Vector3(0, 0.045f, 4.29f), new Vector3(4.75f, 0.09f, 0.48f), limestone, false);

            Box(block, "Glazed Top Floor", new Vector3(0, 6.97f, 1.39f), new Vector3(8.08f, 1.4f, 3.85f), campusGlazing, false);
            for (int i = -4; i <= 4; i++)
                Box(block, "Top Floor Mullion", new Vector3(i, 6.97f, 3.33f), new Vector3(0.062f, 1.4f, 0.05f), creamFrame, false);
            foreach (float side in new[] { -1f, 1f })
            {
                var canopy = Box(block, "Roof Canopy", new Vector3(side * 2.3f, 7.86f, 1.4f),
                    new Vector3(4.66f, 0.11f, 4.85f), portalGrey, false);
                canopy.transform.localRotation = Quaternion.Euler(0f, 0f, side * 5f);
            }
            BatchFacade(block, "StoneAcademicFacade");
        }

        static void BrickBlock(Transform ground)
        {
            var block = CampusBlock(ground, "Computer Science", 12f, redMasonry, creamFrame);
            Box(block, "Cream Storey Band", new Vector3(0, 3.16f, 4.12f), new Vector3(11.5f, 0.16f, 0.16f), creamFrame, false);
            Box(block, "Upper Brick Wing", new Vector3(2.78f, 6.95f, 1.6f), new Vector3(4.58f, 1.5f, 4.72f), redMasonry, false);
            Box(block, "Upper Wing Coping", new Vector3(2.78f, 7.74f, 1.6f), new Vector3(4.82f, 0.13f, 4.96f), creamFrame, false);
            CampusWindows(block, new Vector3(2.78f, 6.98f, 3.99f), 2.7f, 0.89f, 3, creamFrame, campusGlazing);

            foreach (float x in new[] { -4.18f, -2.09f, 0f, 2.09f, 4.18f })
                CampusWindows(block, new Vector3(x, 4.57f, 4.16f), 1.16f, 1.23f, 2, creamFrame, campusGlazing);
            foreach (float x in new[] { -4.18f, -2.09f, 2.09f, 4.18f })
                CampusWindows(block, new Vector3(x, 1.46f, 4.16f), 1.16f, 1.31f, 2, creamFrame, campusGlazing);
            CampusWindows(block, new Vector3(0, 1.23f, 4.16f), 1.77f, 2.38f, 2, creamFrame, campusGlazing);
            SignText(block, "Building Name", "COMPUTER SCIENCE", new Vector3(0, 3.43f, 4.22f), 180f, 0.039f, Color.white);

            var entry = Group(block, "Campus Sign Elevation", new Vector3(-5.75f, 0, 0), -90);
            Box(entry, "Cream Cornice", new Vector3(0, 3.16f, 0.05f), new Vector3(8.2f, 0.16f, 0.15f), creamFrame, false);
            CampusWindows(entry, new Vector3(-2.53f, 4.57f, 0.06f), 1.28f, 1.23f, 2, creamFrame, campusGlazing);
            CampusWindows(entry, new Vector3(2.53f, 4.57f, 0.06f), 1.28f, 1.23f, 2, creamFrame, campusGlazing);
            CampusWindows(entry, new Vector3(0, 1.61f, 0.06f), 2.02f, 1.52f, 3, creamFrame, campusGlazing);
            Box(entry, "Campus Name Plate", new Vector3(0, 4.56f, 0.07f), new Vector3(3.15f, 1.36f, 0.10f), campusGlazing, false);
            SignText(entry, "Campus Name", "COMSATS\nWah Campus", new Vector3(0, 4.56f, 0.13f), 180f, 0.063f, Color.white);
            BatchFacade(block, "BrickAcademicFacade");
        }

        static void WhiteBlock(Transform ground)
        {
            // The east boundary already separates this elevation from the playable grounds.
            var block = Group(ground, "White Academic Block", new Vector3(24.2f, 0, 0.8f), -90);
            Box(block, "White Block", new Vector3(0, 3.38f, 0), new Vector3(25.6f, 6.76f, 5.8f), campusWhite, false);
            Box(block, "Parapet", new Vector3(0, 6.83f, 0), new Vector3(25.8f, 0.18f, 5.92f), creamFrame, false);
            foreach (float y in new[] { 3.49f, 5.25f })
            {
                foreach (float x in new[] { -10.32f, 0f, 10.32f })
                    CampusWindows(block, new Vector3(x, y, 2.94f), x == 0f ? 9.0f : 4.17f, 0.72f, 3, campusWhite, campusGlazing);
            }
            foreach (float x in new[] { -6.56f, 6.56f })
            {
                Box(block, "Grey Portal", new Vector3(x, 2.99f, 3.12f), new Vector3(2.56f, 5.98f, 0.62f), portalGrey, false);
                CampusWindows(block, new Vector3(x, 2.18f, 3.46f), 1.97f, 3.44f, 3, creamFrame, campusGlazing);
            }
            Box(block, "Roof Penthouse", new Vector3(9.39f, 7.39f, 0.12f), new Vector3(5.45f, 1.0f, 4.36f), campusGlazing, false);
            var roof = Box(block, "Sloped Roof", new Vector3(9.39f, 8.01f, 0.12f),
                new Vector3(5.82f, 0.13f, 4.8f), portalGrey, false);
            roof.transform.localRotation = Quaternion.Euler(-6f, 0f, 0f);
            BatchFacade(block, "WhiteAcademicFacade").shadowCastingMode = ShadowCastingMode.Off;
        }

        static MeshRenderer BatchFacade(Transform block, string name) => BatchDetails(block, name,
            block.GetComponentsInChildren<MeshFilter>().Where(f => f.GetComponent<Collider>() == null).ToArray());

        static MeshRenderer BatchDetails(Transform parent, string name, MeshFilter[] parts, MeshRenderer template = null)
        {
            var visual = Group(parent, name, Vector3.zero).gameObject;
            var filter = visual.AddComponent<MeshFilter>();
            var renderer = visual.AddComponent<MeshRenderer>();
            if (template != null)
            {
                filter.sharedMesh = template.GetComponent<MeshFilter>().sharedMesh;
                renderer.sharedMaterials = template.sharedMaterials;
            }
            else
            {
                var groups = parts.GroupBy(part => part.GetComponent<MeshRenderer>().sharedMaterial).ToArray();
                var toLocal = parent.worldToLocalMatrix;
                var sections = groups.Select(group =>
                {
                    var section = new Mesh();
                    section.CombineMeshes(group.Select(part => new CombineInstance
                    {
                        mesh = part.sharedMesh,
                        transform = toLocal * part.transform.localToWorldMatrix
                    }).ToArray());
                    return new CombineInstance { mesh = section };
                }).ToArray();
                var mesh = new Mesh();
                mesh.CombineMeshes(sections, mergeSubMeshes: false, useMatrices: false);
                filter.sharedMesh = AssetStore.Save(mesh, Art, name + ".asset");
                filter.sharedMesh.uv = mesh.uv;
                filter.sharedMesh.tangents = mesh.tangents;
                renderer.sharedMaterials = groups.Select(group => group.Key).ToArray();
                foreach (var section in sections) Object.DestroyImmediate(section.mesh);
                if (mesh != filter.sharedMesh) Object.DestroyImmediate(mesh);
            }
            foreach (var part in parts) Object.DestroyImmediate(part.gameObject);
            return renderer;
        }
    }
}
