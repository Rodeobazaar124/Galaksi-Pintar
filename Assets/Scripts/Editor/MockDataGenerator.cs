#if UNITY_EDITOR
using System.IO;
using UnityEngine;
using UnityEditor;
using SolarSystem.Data;

namespace SolarSystem.Editor
{
    public static class MockDataGenerator
    {
        [MenuItem("Solar System/Generate Educational Assets")]
        public static void GenerateAssets()
        {
            string planetPath = "Assets/Resources/Planets";
            string questionPath = "Assets/Resources/Questions";

            // Create target folders if they do not exist
            if (!Directory.Exists(Application.dataPath + "/Resources/Planets"))
                Directory.CreateDirectory(Application.dataPath + "/Resources/Planets");

            if (!Directory.Exists(Application.dataPath + "/Resources/Questions"))
                Directory.CreateDirectory(Application.dataPath + "/Resources/Questions");

            AssetDatabase.Refresh();

            GeneratePlanetAssets(planetPath);
            GenerateQuestionAssets(questionPath);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Sukses!", "Aset edukasi Planet dan Pertanyaan berhasil dibuat di folder Assets/Resources/!", "OK");
        }

        private static void GeneratePlanetAssets(string basePath)
        {
            // Mercury
            CreatePlanetAsset(basePath, "01_Merkurius", "Merkurius",
                "Planet terdekat dari Matahari dan yang terkecil di Tata Surya.",
                "57,9 Juta Km (0,39 SA)", "4.879 Km", 0,
                new string[] {
                    "Planet terdekat dari Matahari, membuat orbitnya sangat cepat.",
                    "Suhu permukaannya sangat ekstrem, mencapai 430°C di siang hari dan turun hingga -180°C di malam hari.",
                    "Tidak memiliki atmosfer sama sekali untuk memerangkap panas, sehingga suhunya berfluktuasi tajam.",
                    "Ukuran Merkurius hanya sedikit lebih besar dari Bulan milik Bumi."
                });

            // Venus
            CreatePlanetAsset(basePath, "02_Venus", "Venus",
                "Planet kedua dari Matahari yang merupakan benda langit paling terang setelah Bulan.",
                "108 Juta Km (0,72 SA)", "12.104 Km", 0,
                new string[] {
                    "Planet paling panas di Tata Surya kita dengan suhu permukaan stabil 460°C akibat efek rumah kaca yang tebal.",
                    "Dikenal sebagai 'Bintang Kejora' atau 'Bintang Fajar' karena tampak berkilau sangat terang di langit subuh atau magrib.",
                    "Arah rotasinya terbalik (searah jarum jam), berbeda dengan hampir semua planet lain.",
                    "Satu hari di Venus lebih lama daripada satu tahunnya mengorbit Matahari."
                });

            // Earth
            CreatePlanetAsset(basePath, "03_Bumi", "Bumi",
                "Planet ketiga dari Matahari yang merupakan rumah bagi jutaan makhluk hidup.",
                "150 Juta Km (1,00 SA)", "12.742 Km", 1,
                new string[] {
                    "Satu-satunya planet di Tata Surya yang diketahui memiliki kehidupan.",
                    "Sekitar 71% permukaannya tertutup oleh air cair, memberikan warna biru yang khas dari luar angkasa.",
                    "Atmosfer Bumi kaya akan oksigen dan nitrogen yang melindungi kita dari meteor dan radiasi matahari berbahaya.",
                    "Memiliki satu satelit alami yang disebut Bulan."
                });

            // Mars
            CreatePlanetAsset(basePath, "04_Mars", "Mars",
                "Planet keempat dari Matahari yang sering dijuluki Planet Merah.",
                "228 Juta Km (1,52 SA)", "6.779 Km", 2,
                new string[] {
                    "Tampak berwarna kemerahan karena tanahnya kaya akan kandungan karat besi oksida.",
                    "Memiliki gunung berapi terbesar di Tata Surya bernama Olympus Mons, yang tingginya tiga kali lipat Gunung Everest.",
                    "Memiliki ngarai raksasa bernama Valles Marineris yang membentang sepanjang benua.",
                    "Memiliki dua satelit alami berukuran kecil bernama Phobos dan Deimos."
                });

            // Jupiter
            CreatePlanetAsset(basePath, "05_Jupiter", "Jupiter",
                "Planet kelima dari Matahari yang merupakan planet terbesar di Tata Surya.",
                "778 Juta Km (5,20 SA)", "139.820 Km", 79,
                new string[] {
                    "Merupakan raksasa gas dengan massa lebih dari dua kali lipat gabungan seluruh planet lainnya.",
                    "Memiliki badai raksasa legendaris bernama Bintik Merah Raksasa (Great Red Spot) yang telah berkecamuk selama ratusan tahun.",
                    "Berotasi sangat cepat, menyelesaikan satu putaran penuh hanya dalam waktu sekitar 10 jam.",
                    "Memiliki sistem pertahanan gravitasi kuat yang sering menarik komet berbahaya menjauh dari Bumi."
                });

            // Saturnus
            CreatePlanetAsset(basePath, "06_Saturnus", "Saturnus",
                "Planet keenam dari Matahari yang terkenal dengan cincinnya yang megah.",
                "1.430 Juta Km (9,58 SA)", "116.460 Km", 82,
                new string[] {
                    "Memiliki sistem cincin terluas dan paling indah, terdiri dari miliaran keping es, debu, dan batuan.",
                    "Kerapatan planet ini sangat rendah, sehingga jika ada wadah air yang cukup besar, Saturnus akan terapung.",
                    "Satelit terbesarnya, Titan, adalah satu-satunya bulan di Tata Surya yang memiliki atmosfer tebal dan danau cair.",
                    "Suhu di atmosfer Saturnus sangat dingin, berkisar sekitar -178°C."
                });

            // Uranus
            CreatePlanetAsset(basePath, "07_Uranus", "Uranus",
                "Planet ketujuh dari Matahari yang merupakan raksasa es berwarna biru kehijauan.",
                "2.870 Juta Km (19,2 SA)", "50.724 Km", 27,
                new string[] {
                    "Poros rotasinya sangat miring sebesar 98 derajat, membuatnya tampak menggelinding saat mengorbit Matahari.",
                    "Merupakan planet terdingin di Tata Surya dengan suhu atmosfer terendah mencapai -224°C.",
                    "Warna biru kehijauannya disebabkan oleh gas metana di atmosfernya yang menyerap warna merah matahari.",
                    "Memiliki cincin vertikal tipis yang melingkarinya secara tegak lurus."
                });

            // Neptune
            CreatePlanetAsset(basePath, "08_Neptunus", "Neptunus",
                "Planet kedelapan dan paling jauh dari Matahari di Tata Surya kita.",
                "4.500 Juta Km (30,1 SA)", "49.244 Km", 14,
                new string[] {
                    "Planet terjauh dari Matahari, membutuhkan 165 tahun Bumi untuk melakukan satu kali revolusi.",
                    "Memiliki kecepatan angin badai paling dahsyat di Tata Surya, mencapai 2.100 km/jam.",
                    "Dijuluki 'kembaran Uranus' karena ukuran, struktur, dan komposisi gasnya yang sangat mirip.",
                    "Memiliki satelit alami besar bernama Triton yang mengorbit secara retrograd (berlawanan arah rotasi planet)."
                });
        }

        private static void CreatePlanetAsset(string basePath, string fileName, string name, string desc, string distance, string diameter, int moons, string[] facts)
        {
            string fullPath = $"{basePath}/{fileName}.asset";
            
            // Check if asset already exists to avoid overwriting student's design configs
            PlanetData asset = AssetDatabase.LoadAssetAtPath<PlanetData>(fullPath);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<PlanetData>();
                AssetDatabase.CreateAsset(asset, fullPath);
            }

            asset.planetName = name;
            asset.description = desc;
            asset.distanceFromSun = distance;
            asset.diameter = diameter;
            asset.moonsCount = moons;
            asset.funFacts = facts;

            EditorUtility.SetDirty(asset);
        }

        private static void GenerateQuestionAssets(string basePath)
        {
            // Q1
            CreateQuestionAsset(basePath, "Q01", 
                "Planet manakah yang letaknya paling dekat dengan Matahari?",
                new string[] { "Merkurius", "Venus", "Bumi", "Mars" }, 0);

            // Q2
            CreateQuestionAsset(basePath, "Q02", 
                "Planet yang dijuluki sebagai 'Bintang Kejora' atau 'Bintang Fajar' adalah...",
                new string[] { "Merkurius", "Venus", "Mars", "Jupiter" }, 1);

            // Q3
            CreateQuestionAsset(basePath, "Q03", 
                "Satu-satunya planet di Tata Surya yang diketahui memiliki kehidupan adalah...",
                new string[] { "Bumi", "Mars", "Saturnus", "Uranus" }, 0);

            // Q4
            CreateQuestionAsset(basePath, "Q04", 
                "Mengapa permukaan planet Mars tampak berwarna merah kemerahan?",
                new string[] { "Karena tertutup gas metana", "Karena sangat dekat dengan matahari", "Karena tanahnya banyak mengandung karat besi oksida", "Karena memiliki banyak gunung berapi aktif" }, 2);

            // Q5
            CreateQuestionAsset(basePath, "Q05", 
                "Planet terbesar di Tata Surya kita yang memiliki badai raksasa 'Bintik Merah' adalah...",
                new string[] { "Saturnus", "Uranus", "Jupiter", "Neptunus" }, 2);

            // Q6
            CreateQuestionAsset(basePath, "Q06", 
                "Planet indah yang memiliki sistem cincin es, batu, dan debu yang sangat lebar adalah...",
                new string[] { "Jupiter", "Saturnus", "Uranus", "Neptunus" }, 1);

            // Q7
            CreateQuestionAsset(basePath, "Q07", 
                "Planet yang memiliki poros rotasi sangat miring sehingga tampak menggelinding adalah...",
                new string[] { "Uranus", "Neptunus", "Mars", "Venus" }, 0);

            // Q8
            CreateQuestionAsset(basePath, "Q08", 
                "Planet terluar di Tata Surya kita yang memiliki angin badai tercepat adalah...",
                new string[] { "Uranus", "Saturnus", "Bumi", "Neptunus" }, 3);

            // Q9
            CreateQuestionAsset(basePath, "Q09", 
                "Phobos dan Deimos adalah satelit alami berukuran kecil yang mengorbit planet...",
                new string[] { "Merkurius", "Bumi", "Mars", "Jupiter" }, 2);

            // Q10
            CreateQuestionAsset(basePath, "Q10", 
                "Meskipun tidak paling dekat dengan Matahari, planet manakah yang paling panas karena efek rumah kaca?",
                new string[] { "Merkurius", "Venus", "Bumi", "Mars" }, 1);
        }

        private static void CreateQuestionAsset(string basePath, string fileName, string question, string[] options, int correctIdx)
        {
            string fullPath = $"{basePath}/{fileName}.asset";
            
            QuestionData asset = AssetDatabase.LoadAssetAtPath<QuestionData>(fullPath);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<QuestionData>();
                AssetDatabase.CreateAsset(asset, fullPath);
            }

            asset.questionText = question;
            asset.options = options;
            asset.correctOptionIndex = correctIdx;
            asset.isImageSelection = false;

            EditorUtility.SetDirty(asset);
        }
    }
}
#endif
