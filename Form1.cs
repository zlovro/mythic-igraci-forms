using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace mythic_igraci_forms
{
    public partial class Form1 : Form
    {
        [Serializable]
        public struct Category
        {
            public int    id;
            public string name;
            public int    reputation;
            public int    type;
            public string description;
            public string displayName;
            public string prefix;
            public bool   full;

            public override string ToString()
            {
                return (type != 8 && prefix != null) ? $"{prefix} {name}" : name;
            }
        }

        [Serializable]
        public struct Player
        {
            public string n;
            public int[]  v;
            public string p;
            public string a;

            public string     Name        => n;
            public int[]      CategoryIds => v;
            public Category[] Categories  => CategoryIds.Select(pCatId => mCategories.First(pCat => pCat.id == pCatId)).ToArray();
            public string     Position    => p;
            public string     BirthDate   => a;

            public string Id => $"{Name}-{Position}-{BirthDate}";
        }

        private static   Category[]                    mCategories;
        private readonly Dictionary<int, List<Player>> mCategoryIdToPlayers = new();

        public Form1()
        {
            InitializeComponent();

            var gameData = JsonConvert.DeserializeObject<dynamic>(File.ReadAllText("gamedata.json")).gameData;
            mCategories = ((JArray)gameData.categories).ToObject<Category[]>().OrderBy(p => p.ToString()).ToArray();

            comboBoxCat1.Items.AddRange(mCategories.Select(p => p.ToString()).Cast<object>().ToArray());
            comboBoxCat2.Items.AddRange(comboBoxCat1.Items.Cast<object>().ToArray());

            var players  = JsonConvert.DeserializeObject<dynamic>(File.ReadAllText("players.json")).players;
            var players1 = ((JArray)players).ToObject<Player[]>();

            foreach (var player in players1)
            {
                foreach (var catId in player.CategoryIds)
                {
                    if (!mCategoryIdToPlayers.ContainsKey(catId))
                    {
                        mCategoryIdToPlayers[catId] = [];
                    }

                    mCategoryIdToPlayers[catId].Add(player);
                }
            }
        }
        private void comboBoxCat1_SelectedIndexChanged(object sender, EventArgs e)
        {
            TryToSearch();
        }
        private void comboBoxCat2_SelectedIndexChanged(object sender, EventArgs e)
        {
            TryToSearch();
        }

        private void TryToSearch()
        {
            var bothValid = comboBoxCat1.SelectedItem != null && comboBoxCat2.SelectedItem != null;
            tablePlayers.Enabled = bothValid;

            if (!bothValid)
            {
                return;
            }

            var cat1 = mCategories[comboBoxCat1.SelectedIndex];
            var cat2 = mCategories[comboBoxCat2.SelectedIndex];

            var dataSource = new DataTable();

            dataSource.Columns.Add("Player");
            dataSource.Columns.Add("Position");
            dataSource.Columns.Add("Birth Date");

            var cat1Arr = mCategoryIdToPlayers[cat1.id];
            foreach (var plr in mCategoryIdToPlayers[cat2.id].Where(p => cat1Arr.Contains(p)))
            {
                var row = dataSource.NewRow();

                row["Player"]     = plr.Name;
                row["Position"]   = plr.Position;
                row["Birth Date"] = plr.BirthDate;

                dataSource.Rows.Add(row);
            }

            tablePlayers.DataSource = dataSource;
        }
    }
}