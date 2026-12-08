using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebAppPoliMusicV4
{
    public partial class Song : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindData();
                BindDataSet();
            }
        }
        private void BindData()
        {
            ServiceReferenceSong.Song[] songs = new ServiceReferenceSong.WebServiceSongSoapClient().Read();
            if (songs != null && songs.Length > 0)
            {
                gridViewSong.DataSource = songs;
                gridViewSong.DataBind();
            }
        }
        private void BindDataSet()
        {
            DataTable dtSong = new ServiceReferenceSong.WebServiceSongSoapClient().ReadDataSet().Tables[0];
            if (dtSong != null && dtSong.Rows.Count > 0)
            {
                dtSong.Columns.Add("AUDIO_URL", typeof(string));
                foreach (DataRow row in dtSong.Rows)
                {
                    row["AUDIO_URL"] = ResolveAudioUrl(Convert.ToString(row["SONG_PATH"]));
                }

                gridViewSong1.DataSource = dtSong;
                gridViewSong1.DataBind();
            }
        }

        private string ResolveAudioUrl(string path)
        {
            string relativePath = path.Trim().TrimStart('~', '/');
            const string oldFolder = "SongFiles/";
            const string audioFolder = "assets/SongFiles/";

            if (relativePath.StartsWith(oldFolder, StringComparison.OrdinalIgnoreCase))
            {
                relativePath = audioFolder + relativePath.Substring(oldFolder.Length);
            }

            if (!relativePath.StartsWith(audioFolder, StringComparison.OrdinalIgnoreCase))
            {
                return path.Trim();
            }

            string fileName = relativePath.Substring(audioFolder.Length);
            if (fileName.Length == 0 || fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                return string.Empty;
            }

            string virtualPath = "~/" + audioFolder + fileName;
            return File.Exists(Server.MapPath(virtualPath)) ? ResolveUrl(virtualPath) : string.Empty;
        }
    }


}
