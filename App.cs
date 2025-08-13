/*!
 * I am Karo  😊👍
 *
 * Contact me:
 *     https://www.karo.link/
 *     https://github.com/iamkaro
 *     https://www.linkedin.com/in/iamkaro
 *
 * Quran App
 * https://github.com/iamkaro/Quran-App.git
 * Copyright © 2014-2015 developed.
 */


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace QuranApp
{
    public class App
    {
        #region   ---------------------------------------------------   Program   ----------------------------------
        public class Home : My_Form
        {
            public Home()
            {
                Back_ = new My_Form(); Icon_ = new My_Form(); this.Owner = Icon_; Icon_.Owner = Back_; Back_.Show(); Icon_.Show();
                this.Home.Owner = Icon_.Home; Icon_.Home.Owner = Back_.Home; Back_.Home.Owner = this; Back_.Home.Show(); Icon_.Home.Show();
                Player_Quran = new My_Player(); Player_Tarjumhe = new My_Player();
                this.Controls.Add(Player_Quran); this.Controls.Add(Player_Tarjumhe);
                Timer_Load = new Timer(); Timer_Load.Interval = 1; Timer_Load.Tick += Home_Load; Timer_Load.Enabled = true;
                Timer_Quran = new Timer(); Timer_Quran.Tick += Timer_Quran_Tick;
                Timer_Tarjumhe = new Timer(); Timer_Tarjumhe.Tick += Timer_Tarjumhe_Tick;
                Timer_Tafsir = new Timer(); Timer_Tafsir.Tick += Timer_Tafsir_Tick;
                Timer_Player = new Timer(); Timer_Player.Tick += Timer_Player_Tick;
            }
            //-------------------------------------------------------------------// Create Base Motakaier 
            My_Form Back_, Icon_; My_Player Player_Quran, Player_Tarjumhe;
            Timer Timer_Load, Timer_Quran, Timer_Tarjumhe, Timer_Tafsir, Timer_Player;
            byte Quran_Font_Heg = 90, Servis_Font_Heg = 90;
            int__ Language_n = new int__(), Juzh_n = new int__(), Surhe_n = new int__(), Ayhe_n_Max = new int__(), Ayhe_n = new int__();
            int__ Tarjumhe_n = new int__(), Tafsir_n = new int__(), Quran_Fil_n = new int__(), Tarjumhe_Fil_n = new int__();
            Color__ Col_Back = new Color__(), Col_1 = new Color__(), Col_2 = new Color__(), Col_Top = new Color__()
                , Col_Name = new Color__(), Col_Icon_1 = new Color__(), Col_Icon_2 = new Color__(), Col_Txt = new Color__()
                , Col_Txt_Up = new Color__(), Col_Nmaish = new Color__();
            bool__ Dinamic_Color_Back = new bool__(), Dinamic_Color_Name = new bool__(), Dinamic_Color_Icon = new bool__()
                , Dinamic_Color_Txt = new bool__();
            bool[] Juzh_Set_Image_Bool = { false, false, false, false, false, false }
                , Surhe_Set_Image_Bool = { false, false, false, false, false, false }
                , Ayhe_Set_Image_Bool = { false, false, false, false, false, false, true };
            Details_Controls Juzh_Detail, Surhe_Detail, Nzul_Detail, Ayhe_Detail, Ayhe_Tx_Detail, Tarjumhe_Detail, Tafsir_Detail
                , Player_Quran_Panel_Detail, Player_Tarjumhe_Panel_Detail;
            Bitmap[] Language_Names = new Bitmap[4]; Bitmap Home_Name, Home_Nmad;
            Bitmap Home_Tab_0_Name, Home_Tab_1_Name, Home_Tab_2_Name, Home_Tab_3_Name, Home_Tab_4_Name, Home_Tab_5_Name;
            Bitmap Home_Tab_0_1_Name, Home_Tab_0_2_Name, Home_Tab_0_3_Name, Home_Tab_0_4_Name, Home_Tab_0_5_Name, Home_Tab_0_6_Name;
            Bitmap Home_Tab_1_Back_Name, Home_Tab_1_Name_Name, Home_Tab_1_Icon_Name, Home_Tab_1_Txt_Name, Home_Tab_1_Txt_Up_Name,
                Home_Tab_1_Texts_Name, Home_Tab_1_Shafafiat_Name;
            Bitmap Home_Tab_3_Font_1, Home_Tab_3_Font_2;
            Bitmap Juzh_Name, Surhe_Name, Nzul_Name, Ayhe_Name, Ayhe_Tx_Name, Player_Quran_Panel_Name, Player_Tarjumhe_Panel_Name;
            Bitmap[] Home_Tab_1_Icons_Names = new Bitmap[2], Tarjumhe_Names, Tafsir_Names, Qari_Names, Tarjumhe_Names_For_Ply;
            Bitmap[] Juzh_Pages = new Bitmap[6], Surhe_Pages = new Bitmap[6], Ayhe_Pages = new Bitmap[7];
            Bitmap Home_Tab_4_Nmaish, Nzul_Page, Ayhe_Tx_I, Tarjume_I, Tafsir_I;
            string Roor_Url = @"F:\";
            string[] URL_Tarjumhe_Texts = { @"Data\Tarjumhe_Kurdi", @"Data\Tarjumhe_Farsi", @"Data\Tarjumhe_English" }
                , URL_Tafsir_Texts = { @"Data\Tafsir_Rastin" }
                , URL_Quran_Voises = { @"Voice\Quran\Maher Muqli", @"Voice\Quran\Sahd Ghamade", @"Voice\Quran\Mashari Rashd Afasi" }
                , URL_Tarjumhe_Voises = { @"Voice\Tarjumhe\Kurdi", @"Voice\Tarjumhe\Farsi", @"Voice\Tarjumhe\English" };
            //-------------------------------------------------------------------// Set Base Value Motakaier And Dizin
            void Set_Base_Value_Motakaier_And_Dizin()
            {
                Language_n.i = 2; Juzh_n.i = 1; Surhe_n.i = 1; Ayhe_n_Max.i = 7; Ayhe_n.i = 0;
                Tarjumhe_n.i = 0; Tafsir_n.i = 0; Quran_Fil_n.i = 0; Tarjumhe_Fil_n.i = 0;
                Player_Quran.settings.volume = 70; Player_Tarjumhe.settings.volume = 80;
                Back_.Opacity = Back_.Home.Opacity = 0.7; Icon_.Opacity = Icon_.Home.Opacity = 0.88;
                Dinamic_Color_Back.b = true; Dinamic_Color_Icon.b = true; Dinamic_Color_Name.b = true; Dinamic_Color_Txt.b = true;
                Col_Nmaish.c = Color.FromArgb(254, 254, 254); Quran_Font_Heg = 90; Servis_Font_Heg = 90;
                int W = Screen.PrimaryScreen.Bounds.Width - 9;
                Ayhe_Detail = new Details_Controls(new Point(3, 7), new Size((W * 8) / 24, 110), 33, 20, 'B');
                Nzul_Detail = new Details_Controls(new Point(Ayhe_Detail.This_Point.X + Ayhe_Detail.This_Size.Width + 1, 7)
                    , new Size((W * 2) / 24, 110), 33, 0, 'N');
                Surhe_Detail = new Details_Controls(new Point(Nzul_Detail.This_Point.X + Nzul_Detail.This_Size.Width + 1, 7)
                    , new Size((W * 8) / 24, 110), 33, 20, 'B');
                Juzh_Detail = new Details_Controls(new Point(Surhe_Detail.This_Point.X + Surhe_Detail.This_Size.Width + 1, 7)
                    , new Size((W * 6) / 24, 110), 33, 20, 'B');
                W = W + 3; Ayhe_Tx_Detail = new Details_Controls(new Point(3, 120), new Size(W, 57 + Quran_Font_Heg), 33, 20, 'B');
                Player_Quran_Panel_Detail = new Details_Controls(new Point(3, Ayhe_Tx_Detail.This_Point.Y + 3 + Ayhe_Tx_Detail.This_Size.Height)
                    , new Size(W / 2, 70), 33, 0, 'N');
                Player_Tarjumhe_Panel_Detail = new Details_Controls(
                    new Point(4 + Player_Quran_Panel_Detail.This_Size.Width, Player_Quran_Panel_Detail.This_Point.Y)
                    , new Size(W / 2, 70), 33, 0, 'N');
                Tarjumhe_Detail = new Details_Controls(
                    new Point(3, Player_Quran_Panel_Detail.This_Point.Y + 3 + Player_Quran_Panel_Detail.This_Size.Height)
                    , new Size(W, ((Screen.PrimaryScreen.Bounds.Height - Player_Quran_Panel_Detail.This_Point.Y
                        - Player_Quran_Panel_Detail.This_Size.Height - 10) / 2) - 1), 33, 20, 'R');
                Tafsir_Detail = new Details_Controls(new Point(3, Tarjumhe_Detail.This_Point.Y + Tarjumhe_Detail.This_Size.Height + 3)
                    , new Size(W, Tarjumhe_Detail.This_Size.Height), 33, 20, 'R');
            }
            //-------------------------------------------------------------------// Home Load
            void Home_Load(object s, EventArgs e)
            {
                Back_.Visible = Icon_.Visible = this.Visible = false; Back_.Home.Visible = Icon_.Home.Visible = this.Home.Visible = false;
                Set_Base_Value_Motakaier_And_Dizin(); int i, j;
                //+++++++++++++++++++++++++++++++++++++++++++++++++// Home 
                Home_Name = S_Font_Names_Form(
                    new Lin_(new Harf_[] { new Harf_(new byte[] { 106, 0 }), new Harf_(new byte[] { 93, 0 }) // Karo 
                        , new Harf_(new byte[] { 110, 0 }), new Harf_(new byte[] { 113, 0 }), new Harf_(new byte[] { 83, 0 }) }), 41);
                Bitmap II, I = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 8, 0 }), new Harf_(new byte[] { 40, 2 })
                    , new Harf_(new byte[] { 40, 3 }), new Harf_(new byte[] { 44, 1 }), new Harf_(new byte[] { 8, 0 })
                    , new Harf_(new byte[] { 38, 2 }), new Harf_(new byte[] { 12, 3 }), new Harf_(new byte[] { 23, 1 }) }), 42);
                Home_Nmad = new Bitmap(I.Width - 8, 45); Graphics G = Graphics.FromImage(Home_Nmad); G.Clear(Color.Black);
                G.FillRectangle(new SolidBrush(Color.FromArgb(255, 250, 0)), (Home_Nmad.Width / 2) - 2, 35, 3, 46);
                G.DrawLine(new Pen(new SolidBrush(Color.FromArgb(215, 210, 0))), (Home_Nmad.Width / 2) - 3, 35, (Home_Nmad.Width / 2) - 3, 45);
                G.DrawLine(new Pen(new SolidBrush(Color.FromArgb(215, 210, 0))), (Home_Nmad.Width / 2) + 1, 35, (Home_Nmad.Width / 2) + 1, 45);
                G.DrawLine(new Pen(new SolidBrush(Color.FromArgb(175, 170, 0))), (Home_Nmad.Width / 2) - 4, 35, (Home_Nmad.Width / 2) - 4, 45);
                G.DrawLine(new Pen(new SolidBrush(Color.FromArgb(175, 170, 0))), (Home_Nmad.Width / 2) + 2, 35, (Home_Nmad.Width / 2) + 2, 45);
                G.FillPolygon(new SolidBrush(Color.FromArgb(225, 220, 90)), new Point[] { new Point((Home_Nmad.Width / 2) - 7, 45)
                    , new Point((Home_Nmad.Width / 2) - 7, 43), new Point((Home_Nmad.Width / 2)-1, 40) , new Point((Home_Nmad.Width / 2) + 6, 43)
                    , new Point((Home_Nmad.Width / 2) + 6, 46)});
                G.DrawArc(new Pen(new SolidBrush(Color.FromArgb(255, 250, 0)), 2), 1, 1, Home_Nmad.Width - 2, 33, 0, 360);
                G.DrawArc(new Pen(new SolidBrush(Color.FromArgb(205, 200, 0)), 2), 2, 2, Home_Nmad.Width - 4, 31, 0, 360);
                G.DrawArc(new Pen(new SolidBrush(Color.FromArgb(205, 200, 0)), 1), 0, 0, Home_Nmad.Width, 35, 0, 360);
                II = new Bitmap(Home_Nmad.Width, 33); Graphics.FromImage(II).DrawImage(I, -4, -5);
                I = new Bitmap(1, 1); Graphics.FromImage(I).Clear(Color.Black);
                for (i = 0; i < II.Width; i++)
                    for (j = 0; j < II.Height; j++)
                        if (II.GetPixel(i, j) != I.GetPixel(0, 0)) Home_Nmad.SetPixel(i, j, II.GetPixel(i, j));
                Language_Names[0] = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 8, 0 }), new Harf_(new byte[] { 40, 2 })
                    , new Harf_(new byte[] { 33, 3 }), new Harf_(new byte[] { 23, 1 }), new Harf_(new byte[] { 12, 2 })
                    , new Harf_(new byte[] { 48, 3 }), new Harf_(new byte[] { 14, 1 }) }), 41);
                Language_Names[1] = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 38, 2 }), new Harf_(new byte[] { 45, 1 })
                    , new Harf_(new byte[] { 23, 0 }), new Harf_(new byte[] { 21, 0 }), new Harf_(new byte[] { 48, 0 }) }), 41);
                Language_Names[2] = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 35, 2 }), new Harf_(new byte[] { 8, 1 })
                    , new Harf_(new byte[] { 23, 0 }), new Harf_(new byte[] { 27, 2 }), new Harf_(new byte[] { 48, 1 }) }), 41);
                Language_Names[3] = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 100, 0 }), new Harf_(new byte[] { 111, 0 })
                    , new Harf_(new byte[] { 101, 0 }), new Harf_(new byte[] { 104, 0 }), new Harf_(new byte[] { 99, 0 })
                    , new Harf_(new byte[] { 106, 0 }), new Harf_(new byte[] { 71, 0 }) }), 41);
                Home.Home.Create_a_Home_Panel(Icon_.Home.Home, Back_.Home.Home, DATA.Quran_R, Home_Name, Home_Nmad, Col_Back, Col_1, Col_2, Col_Top
                    , Col_Icon_1, Col_Icon_2, Col_Name, Col_Txt, Col_Txt_Up, Col_Nmaish, Dinamic_Color_Back, Dinamic_Color_Name
                    , Dinamic_Color_Icon, Dinamic_Color_Txt, Language_n, Language_Names);
                Home.Home.Exit_Home.C += Home_Exit_Home; Home.Home.Home_Set_Location.C += Home_Set_Location;
                Back_.Home.Location = Icon_.Home.Location = Home.Location = Home.Home.Home_Get_Point();
                Juzh.Location = Home.Home.Home_Get_Point(); Surhe.Location = Home.Home.Home_Get_Point();
                Nzul.Location = Home.Home.Home_Get_Point(); Ayhe.Location = Home.Home.Home_Get_Point();
                Ayhe_Tx.Location = Home.Home.Home_Get_Point(); Tarjumhe.Location = Home.Home.Home_Get_Point();
                Tafsir.Location = Home.Home.Home_Get_Point(); Player_Quran_Panel.Location = Home.Home.Home_Get_Point();
                Player_Tarjumhe_Panel.Location = Home.Home.Home_Get_Point();
                //+++++++++++++++++++++++++++++++++++++++++++++++++// Controls
                int__ val_min = new int__(), val_max = new int__(); val_min.i = 1; val_max.i = 30;
                Juzh.Create_a_Control(Icon_.Juzh, Back_.Juzh, Juzh_Detail, Juzh_Pages, Juzh_Set_Image_Bool, Col_Back, Col_1, Col_2, Col_Top
                    , Col_Name, Col_Txt, Col_Txt_Up, Juzh_n, val_min, val_max);
                val_max = new int__(); val_max.i = 114;
                Surhe.Create_a_Control(Icon_.Surhe, Back_.Surhe, Surhe_Detail, Surhe_Pages, Surhe_Set_Image_Bool, Col_Back, Col_1
                    , Col_2, Col_Top, Col_Name, Col_Txt, Col_Txt_Up, Surhe_n, val_min, val_max);
                Nzul.Create_a_No_Control(Icon_.Nzul, Back_.Nzul, Nzul_Detail, Col_Back, Col_1, Col_2, Col_Top, Col_Name, Col_Txt_Up);
                val_min = new int__(); val_min.i = 0;
                Ayhe.Create_a_Control(Icon_.Ayhe, Back_.Ayhe, Ayhe_Detail, Ayhe_Pages, Ayhe_Set_Image_Bool, Col_Back, Col_1, Col_2, Col_Top
                    , Col_Name, Col_Txt, Col_Txt_Up, Ayhe_n, val_min, Ayhe_n_Max);
                Ayhe_Tx.Create_a_Txt_WE(Icon_.Ayhe_Tx, Back_.Ayhe_Tx, Ayhe_Tx_Detail, Col_Back, Col_1, Col_2, Col_Top, Col_Name, Col_Nmaish
                    , DATA.Quran_L, DATA.Quran_R);
                Player_Quran_Panel.Create_a_Panel_Player(Icon_.Player_Quran_Panel, Back_.Player_Quran_Panel, Player_Quran_Panel_Detail
                    , Col_Back, Col_1, Col_2, Col_Top, Col_Name, Col_Icon_1, Col_Icon_2, Col_Txt_Up, Player_Quran, Quran_Fil_n);
                Player_Tarjumhe_Panel.Create_a_Panel_Player(Icon_.Player_Tarjumhe_Panel, Back_.Player_Tarjumhe_Panel, Player_Tarjumhe_Panel_Detail
                    , Col_Back, Col_1, Col_2, Col_Top, Col_Name, Col_Icon_1, Col_Icon_2, Col_Txt_Up, Player_Tarjumhe, Tarjumhe_Fil_n);
                Tarjumhe.Create_a_Txt_NS(Icon_.Tarjumhe, Back_.Tarjumhe, Tarjumhe_Detail, Col_Back, Col_1, Col_2, Col_Top, Col_Name, Col_Nmaish, Tarjumhe_n);
                Tafsir.Create_a_Txt_NS(Icon_.Tafsir, Back_.Tafsir, Tafsir_Detail, Col_Back, Col_1, Col_2, Col_Top, Col_Name, Col_Nmaish, Tafsir_n);
                //+++++++++++++++++++++++++++++++++++++++++++++++++// Set Sizes and Loc               
                Juzh.Size = new System.Drawing.Size(0, 0); Surhe.Size = new System.Drawing.Size(0, 0);
                Nzul.Size = new System.Drawing.Size(0, 0); Ayhe.Size = new System.Drawing.Size(0, 0);
                Ayhe_Tx.Size = new System.Drawing.Size(0, 0); Player_Quran_Panel.Size = new System.Drawing.Size(0, 0);
                Player_Tarjumhe_Panel.Size = new System.Drawing.Size(0, 0);
                Tarjumhe.Size = new System.Drawing.Size(0, 0); Tafsir.Size = new System.Drawing.Size(0, 0);
                ///////////////////
                Juzh.Location = Home.Home.Home_Get_Point(); Surhe.Location = Home.Home.Home_Get_Point();
                Nzul.Location = Home.Home.Home_Get_Point(); Ayhe.Location = Home.Home.Home_Get_Point();
                Ayhe_Tx.Location = Home.Home.Home_Get_Point(); Tarjumhe.Location = Home.Home.Home_Get_Point();
                Tafsir.Location = Home.Home.Home_Get_Point(); Player_Quran_Panel.Location = Home.Home.Home_Get_Point();
                Player_Tarjumhe_Panel.Location = Home.Home.Home_Get_Point();
                //+++++++++++++++++++++++++++++++++++++++++++++++++// Set Events
                Home.Home.Home_Evant_Set_Colors.C += Evant_Set_Colors; Home.Home.Home_Evant_Set_Names.C += Home_Evant_Set_Names;
                Home.Home.Home_Evant_Opacity_Back_Control.C += Evant_Opacity_Back;
                Home.Home.Home_Opacity_Back_Control_Vlume_Double = Back_.Opacity;
                Home.Home.Home_Evant_Opacity_Icon_Control.C += Evant_Opacity_Icon;
                Home.Home.Home_Opacity_Icon_Control_Vlume_Double = Icon_.Opacity;
                Home.Home.Home_Botom_1.C += Home_Botom_1; Home.Home.Home_Botom_2.C += Home_Botom_2;
                Home.Home.Home_Botom_3.C += Home_Botom_3; Home.Home.Home_Botom_4.C += Home_Botom_4;
                Home.Home.Home_Botom_5.C += Home_Botom_5; Home.Home.Home_Botom_6.C += Home_Botom_6;
                /////////////////////////                
                Juzh.Controls_Set_Name.C += Juzh_Controls_Set_Name; Surhe.Controls_Set_Name.C += Surhe_Controls_Set_Name;
                Nzul.Controls_Set_Name.C += Nzul_Controls_Set_Name; Ayhe.Controls_Set_Name.C += Ayhe_Controls_Set_Name;
                Ayhe_Tx.Controls_Set_Name.C += Ayhe_Tx_Controls_Set_Name; Tarjumhe.Controls_Set_Name.C += Tarjumhe_Controls_Set_Name;
                Tafsir.Controls_Set_Name.C += Tafsir_Controls_Set_Name;
                Player_Quran_Panel.Controls_Set_Name.C += Player_Quran_Panel_Controls_Set_Name;
                Player_Tarjumhe_Panel.Controls_Set_Name.C += Player_Tarjumhe_Panel_Controls_Set_Name;
                Player_Quran_Panel.Panel_Player_Event_Fil_Nam.C += Player_Quran_Panel_Panel_Player_Event_Fil_Nam;
                Player_Tarjumhe_Panel.Panel_Player_Event_Fil_Nam.C += Player_Tarjumhe_Panel_Panel_Player_Event_Fil_Nam;
                //////////////////////
                Juzh.Control_Evant_Pages_Images_Now.C += Juzh_Evant_Pages_Images_Now; Juzh.Control_Sent_Event_Images_Now();
                Surhe.Control_Evant_Pages_Images_Now.C += Surhe_Evant_Pages_Images_Now; Surhe.Control_Sent_Event_Images_Now();
                Ayhe.Control_Evant_Pages_Images_Now.C += Ayhe_Evant_Pages_Images_Now; Ayhe.Control_Sent_Event_Images_Now();
                Nzul.No_Control_Evant_Page_Image_Now.C += Nzul_Evant_Pages_Images_Now; Nzul.No_Control_Sent_Event_Images_Now();
                //////////////////////
                Juzh.Close_Controls.C += Juzh_Close_Controls; Surhe.Close_Controls.C += Surhe_Close_Controls;
                Nzul.Close_Controls.C += Nzul_Close_Controls; Ayhe.Close_Controls.C += Ayhe_Close_Controls;
                Ayhe_Tx.Close_Controls.C += Ayhe_Tx_Close_Controls; Tarjumhe.Close_Controls.C += Tarjumhe_Close_Controls;
                Tafsir.Close_Controls.C += Tafsir_Close_Controls; Player_Quran_Panel.Close_Controls.C += Player_Quran_Panel_Close_Controls;
                Player_Tarjumhe_Panel.Close_Controls.C += Player_Tarjumhe_Panel_Close_Controls;
                Juzh.Control_Evant_Cange_Value.C += Juzh_Evant_Cange_Value; Juzh.Control_Evant_Get_Image.C += Juzh_Evant_Set_Image;
                Juzh.Control_Evant_Eqval.C += Juzh_Evant_Eqval;
                Surhe.Control_Evant_Cange_Value.C += Surhe_Evant_Cange_Value; Surhe.Control_Evant_Get_Image.C += Surhe_Evant_Set_Image;
                Surhe.Control_Evant_Eqval.C += Surhe_Evant_Eqval;
                Ayhe.Control_Evant_Get_Image.C += Ayhe_Evant_Set_Image; Ayhe.Control_Evant_Eqval.C += Ayhe_Evant_Eqval;
                Ayhe_Tx.Txt_WE_Evant_Set_Image.C += Ayhe_Tx_Evant_Set_Image; Ayhe_Tx.Txt_WE_Evant_HS_Move.C += Ayhe_Tx_EventMove;
                Ayhe_Tx.Txt_WE_Evant_HS_Left.C += Ayhe_Tx_Event_Left; Ayhe_Tx.Txt_WE_Evant_HS_Right.C += Ayhe_Tx_Event_Right;
                Tarjumhe.Txt_NS_Evant_Set_Image.C += Tarjumhe_Evant_Set_Image; Tarjumhe.Txt_NS_Evant_HS_Move.C += Tarjumhe_EventMove;
                Tarjumhe.Txt_NS_Evant_HS_Left.C += Tarjumhe_Event_Left; Tarjumhe.Txt_NS_Evant_HS_Right.C += Tarjumhe_Event_Right;
                Tarjumhe.Txt_NS_Event_Cange_Name.C += Tarjumhe_Event_Cange_Name;
                Tafsir.Txt_NS_Evant_Set_Image.C += Tafsir_Evant_Set_Image; Tafsir.Txt_NS_Evant_HS_Move.C += Tafsir_EventMove;
                Tafsir.Txt_NS_Evant_HS_Left.C += Tafsir_Event_Left; Tafsir.Txt_NS_Evant_HS_Right.C += Tafsir_Event_Right;
                Tafsir.Txt_NS_Event_Cange_Name.C += Tafsir_Event_Cange_Name;
                ///////////////////////
                Home.Home.Home_Evant_Tab_3_Font_1.C += Home_Evant_Tab_3_Font_1; Home.Home.Home_Evant_Tab_3_Font_2.C += Home_Evant_Tab_3_Font_2;
                Home.Home.Home_Tab_3_Font_1_Set_Value = Taqsim(Quran_Font_Heg, 255);
                Home.Home.Home_Tab_3_Font_2_Set_Value = Taqsim(Servis_Font_Heg, 255);
                //+++++++++++++++++++++++++++++++++++++++++++++++++// Set_Font                                
                for (i = 0; i < Q_F.Horuf.Length; i++)
                    for (j = 0; j < Q_F.Horuf[i].G_.Length; j++) Q_F.Horuf[i].G_[j].Create_Hrf(Quran_Font_Heg, true, 125);
                for (i = 0; i < Q_F.Harakat.Length; i++) Q_F.Harakat[i].Create_Hrf(Quran_Font_Heg, true, 125);
                Q_F.L_Img.Create_Hrf(Quran_Font_Heg, true, 125);
                Ayhe_Tx.Txt_WE_Font_Heght(Quran_Font_Heg);
                ///////////////////////
                for (i = 0; i < T_F.Horuf.Length; i++)
                    for (j = 0; j < T_F.Horuf[i].G_.Length; j++) T_F.Horuf[i].G_[j].Create_Hrf(Servis_Font_Heg, true, 125);
                for (i = 0; i < T_F.Harakat.Length; i++) T_F.Harakat[i].Create_Hrf(Servis_Font_Heg, true, 125);
                T_F.L_Img.Create_Hrf(Servis_Font_Heg, true, 125);
                ///////////////////////////////////                
                Ayhe.Control_Set_Value(Ayhe_n.i);
                //+++++++++++++++++++++++++++++++++++++++++++++++++// Players
                Player_Quran.Player_END += Player_Quran_Player_END; Player_Tarjumhe.Player_END += Player_Tarjumhe_Player_END;
                Player_Quran_Panel.Panel_Player_Evant_Play.C += Player_Quran_Panel_Evant_Play;
                Player_Tarjumhe_Panel.Panel_Player_Evant_Play.C += Player_Tarjumhe_Panel_Evant_Play;
                //+++++++++++++++++++++++++++++++++++++++++++++++++// Finalzaition
                Timer_Load.Tick -= Home_Load; Timer_Load.Tick += Timer_Open_Forms;
                Timer_Load.Interval = 40; Timer_Load.Enabled = false; Set_Names();
                Timer_Quran.Interval = 40; Timer_Quran.Enabled = false;
                Timer_Tarjumhe.Interval = 40; Timer_Tarjumhe.Enabled = false;
                Timer_Tafsir.Interval = 40; Timer_Tafsir.Enabled = false;
                Timer_Player.Interval = 100; Timer_Player.Enabled = false;
                Back_.Visible = Icon_.Visible = this.Visible = true; Back_.Home.Visible = Icon_.Home.Visible = this.Home.Visible = true;
                Back_.Activate(); Icon_.Activate(); this.Activate(); Back_.Home.Activate(); Icon_.Home.Activate(); this.Home.Activate();
            }
            //-------------------------------------------------------------------// Players 
            int Ayhe_Harf_n = 0;
            void Player_Quran_Panel_Evant_Play(My_Page P)
            {
                if (Player_Tarjumhe_Panel.Panel_Player_Get_Play_ON() == false)
                {
                    if (Player_Quran_Panel.Panel_Player_Get_Play_ON() == true)
                    {
                        Player_Quran.String_URL = Roor_Url
                            + URL_Quran_Voises[Quran_Fil_n.i] + @"\S[" + Surhe_n.i.ToString() + "][" + Ayhe_n.i.ToString() + "].mp3";
                        Timer_Player.Enabled = true;
                    }
                    else { Player_Quran.Player_OFF(); Player_Tarjumhe.Player_OFF(); }
                }
            }
            void Player_Tarjumhe_Panel_Evant_Play(My_Page P)
            {
                if (Player_Quran_Panel.Panel_Player_Get_Play_ON() == false)
                {
                    if (Player_Tarjumhe_Panel.Panel_Player_Get_Play_ON() == true)
                    {
                        Player_Tarjumhe.String_URL = Roor_Url
                          + URL_Tarjumhe_Voises[Tarjumhe_Fil_n.i] + @"\S[" + Surhe_n.i.ToString() + "][" + Ayhe_n.i.ToString() + "].mp3";
                        Timer_Player.Enabled = true;
                    }
                    else { Player_Quran.Player_OFF(); Player_Tarjumhe.Player_OFF(); }
                }
            }
            void Player_Quran_Player_END(My_Page P)
            {
                if (Player_Tarjumhe_Panel.Panel_Player_Get_Play_ON() == true)
                {
                    Player_Tarjumhe.String_URL = Roor_Url
                        + URL_Tarjumhe_Voises[Tarjumhe_Fil_n.i] + @"\S[" + Surhe_n.i.ToString() + "][" + Ayhe_n.i.ToString() + "].mp3";
                    Player_Quran.String_URL = "";
                }
                else
                {
                    Ayhe_n.i += 1;
                    if (Ayhe_n.i > Ayhe_n_Max.i)
                    {
                        Surhe_n.i += 1; Ayhe_n.i = 0; Quran.A A;
                        if (Surhe_n.i > 114) { A = Quran_.GetData(1, 0); Juzh.Control_Set_Value_Fix(1); Surhe.Control_Set_Value_Fix(1); }
                        else { A = Quran_.GetData(Surhe_n.i, 0); Juzh.Control_Set_Value(A.Ayhe[A.L[0], 1]); Surhe.Control_Set_Value(Surhe_n.i); }
                        Ayhe_n_Max.i = A.L[1]; Ayhe.Control_Set_Value_Fix(Ayhe_n.i);
                    }
                    else { Ayhe.Control_Set_Value(Ayhe_n.i); }
                    Player_Quran.String_URL = Roor_Url
                        + URL_Quran_Voises[Quran_Fil_n.i] + @"\S[" + Surhe_n.i.ToString() + "][" + Ayhe_n.i.ToString() + "].mp3";
                    Player_Tarjumhe.String_URL = "";
                }
            }
            void Player_Tarjumhe_Player_END(My_Page P)
            {
                Ayhe_n.i += 1;
                if (Ayhe_n.i > Ayhe_n_Max.i)
                {
                    Surhe_n.i += 1; Ayhe_n.i = 0; Quran.A A;
                    if (Surhe_n.i > 114) { A = Quran_.GetData(1, 0); Juzh.Control_Set_Value_Fix(1); Surhe.Control_Set_Value_Fix(1); }
                    else { A = Quran_.GetData(Surhe_n.i, 0); Juzh.Control_Set_Value(A.Ayhe[A.L[0], 1]); Surhe.Control_Set_Value(Surhe_n.i); }
                    Ayhe_n_Max.i = A.L[1]; Ayhe.Control_Set_Value_Fix(Ayhe_n.i);
                }
                else { Ayhe.Control_Set_Value(Ayhe_n.i); }
                if (Player_Quran_Panel.Panel_Player_Get_Play_ON() == true)
                {
                    Player_Quran.String_URL = Roor_Url
                        + URL_Quran_Voises[Quran_Fil_n.i] + @"\S[" + Surhe_n.i.ToString() + "][" + Ayhe_n.i.ToString() + "].mp3";
                    Player_Tarjumhe.String_URL = "";
                }
                else
                {
                    Player_Tarjumhe.String_URL = Roor_Url
                        + URL_Tarjumhe_Voises[Tarjumhe_Fil_n.i] + @"\S[" + Surhe_n.i.ToString() + "][" + Ayhe_n.i.ToString() + "].mp3";
                    Player_Quran.String_URL = "";
                }
            }
            void Timer_Player_Tick(object s, EventArgs e)
            {
                if (Player_Quran_Panel.Panel_Player_Get_Play_ON() == true & Player_Quran.String_URL != "")
                {
                    Player_Quran.Player_ON();
                    Ayhe_Harf_n = Data_Ayhe.L.Length - 1
                        - (int)(((Data_Ayhe.L.Length - 2) * Player_Quran.Ctlcontrols.currentPosition) / Player_Quran.currentMedia.duration);
                    if (Ayhe_Harf_n > Ayhe_Tx_Objs.Harf_H)
                    {
                        if (Ayhe_Harf_n < Ayhe_Tx_Objs.Harf_E)
                        {
                            if (ABS_Get(Ayhe_Tx_Objs.Harf_ - Ayhe_Harf_n) >= Ayhe_Tx_Objs.Harf_H)
                            {
                                Ayhe_Tx_Objs.Harf_ = Ayhe_Harf_n - Ayhe_Tx_Objs.Harf_H;
                                if (Ayhe_Tx_Objs.Harf_ < Ayhe_Tx_Objs.Harf_H) Ayhe_Tx_Objs.Harf_ = Ayhe_Tx_Objs.Harf_H;
                            }
                        }
                        else { Ayhe_Tx_Objs.Harf_ = Ayhe_Tx_Objs.Harf_E; }
                    }
                    else { Ayhe_Tx_Objs.Harf_ = Ayhe_Tx_Objs.Harf_H; }
                    if (Ayhe_Tx_Objs.Harf_ != Ayhe_Tx_Objs.Harf_Timer)
                    {
                        Timer_Quran.Enabled = true;
                        Ayhe_Tx.Txt_WE_Control_Vlume_Double
                            = Taqsim(Ayhe_Tx_Objs.Harf_ - Ayhe_Tx_Objs.Harf_E, Ayhe_Tx_Objs.Harf_H - Ayhe_Tx_Objs.Harf_E);
                    }
                }
                if (Player_Tarjumhe_Panel.Panel_Player_Get_Play_ON() == true & Player_Tarjumhe.String_URL != "")
                {
                    Player_Tarjumhe.Player_ON();
                    Tarjumhe_Obj.Lin_n
                        = (int)((Data_Tarjumhe.L_S.Length * Player_Tarjumhe.Ctlcontrols.currentPosition) / Player_Tarjumhe.currentMedia.duration);
                    if (Tarjumhe_Obj.Lin_n >= Data_Tarjumhe.L_S.Length) Tarjumhe_Obj.Lin_n = Data_Tarjumhe.L_S.Length - 1;
                    if (Tarjumhe_Obj.Lin_n != Tarjumhe_Obj.Lin_Timer)
                    {
                        Tarjumhe.Txt_NS_Control_Vlume_Double
                            = (Data_Tarjumhe.L_S.Length > 1) ? Taqsim(Tarjumhe_Obj.Lin_n, Data_Tarjumhe.L_S.Length - 1) : 0;
                        Timer_Tarjumhe.Enabled = true;
                    }
                }
                if (Player_Quran_Panel.Panel_Player_Get_Play_ON() == false & Player_Tarjumhe_Panel.Panel_Player_Get_Play_ON() == false)
                { Timer_Player.Enabled = false; }
            }
            int ABS_Get(int i) { if (i < 0) { return (-i); } else { return (i); } }
            //-------------------------------------------------------------------// Set Fonts Now
            void Set_S_Font_Now(char Harf_Harakat_L, byte i, byte j, byte H, bool Hrkt)
            {
                if (Harf_Harakat_L == 'H') S_F.Horuf[i].G_[j].Create_Hrf(H, Hrkt, 120);
                else if (Harf_Harakat_L == 'L') S_F.L_Img.Create_Hrf(H, Hrkt, 120);
                else S_F.Harakat[i].Create_Hrf(H, Hrkt, 120);
            }
            void Home_Evant_Tab_3_Font_1(My_Page P)
            {
                int i, j; Quran_Font_Heg = (byte)Home.Home.Home_Tab_3_Font_1_Get(255); if (Quran_Font_Heg < 30) Quran_Font_Heg = 30;
                Home.Home.Home_Tab_3_Font_1_Set_Value = Taqsim(Quran_Font_Heg, 255);
                for (i = 0; i < Q_F.Horuf.Length; i++)
                    for (j = 0; j < Q_F.Horuf[i].G_.Length; j++) Q_F.Horuf[i].G_[j].Create_Hrf(Quran_Font_Heg, true, 125);
                for (i = 0; i < Q_F.Harakat.Length; i++) Q_F.Harakat[i].Create_Hrf(Quran_Font_Heg, true, 125);
                Q_F.L_Img.Create_Hrf(Quran_Font_Heg, true, 125);
                Ayhe_Tx.Txt_WE_Font_Heght(Quran_Font_Heg);

            }
            void Home_Evant_Tab_3_Font_2(My_Page P)
            {
                int i, j; Servis_Font_Heg = (byte)Home.Home.Home_Tab_3_Font_2_Get(255); if (Servis_Font_Heg < 30) Servis_Font_Heg = 30;
                Home.Home.Home_Tab_3_Font_2_Set_Value = Taqsim(Servis_Font_Heg, 255);
                for (i = 0; i < T_F.Horuf.Length; i++)
                    for (j = 0; j < T_F.Horuf[i].G_.Length; j++) T_F.Horuf[i].G_[j].Create_Hrf(Servis_Font_Heg, true, 125);
                for (i = 0; i < T_F.Harakat.Length; i++) T_F.Harakat[i].Create_Hrf(Servis_Font_Heg, true, 125);
                T_F.L_Img.Create_Hrf(Servis_Font_Heg, true, 125); Write_Tarjumhe(); Write_Tafsir(true);
            }
            //-------------------------------------------------------------------// Controls
            void Juzh_Evant_Pages_Images_Now(My_Page P, bool Heg)
            {
                int i;
                if (Heg == true)
                {
                    int j, W;
                    W = 0; Set_S_Font_Now('H', 0, 0, (byte)((P.Height > 255) ? 255 : ((P.Height < 15) ? 15 : P.Height)), false);
                    for (i = 0; i < 10; i++)
                    {
                        j = Width_Image_For_Lin_In_Softwer_Font(GetData_Of_Numbers(i), (byte)S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg, false);
                        if (j > W) W = j;
                    }
                    W = W * 3; for (i = 0; i < Juzh_Pages.Length; i++) Juzh_Pages[i] = new Bitmap(W, S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg);
                }
                else
                {
                    int j, W;
                    W = 0; Set_S_Font_Now('H', 0, 0, 255, true);
                    for (i = 0; i < 10; i++) { j = Width_Image_For_Lin_In_Softwer_Font(GetData_Of_Numbers(i), 255, true); if (j > W) W = j; }
                    W = W * 3;
                    if (W < P.Width) { for (i = 0; i < Juzh_Pages.Length; i++) Juzh_Pages[i] = new Bitmap(W, S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg); }
                    else
                    {
                        j = (P.Width * S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg) / W; W = P.Width;
                        if (j < 15) { j = 15; Set_S_Font_Now('H', 0, 0, 15, false); W = S_F.Horuf[0].G_[0].H.Hrf_Dit.Wig * 3; }
                        for (i = 0; i < Juzh_Pages.Length; i++) Juzh_Pages[i] = new Bitmap(W, j);
                    }
                }
                Juzh.Control_Set_Now_Images(Juzh_Pages);
                int g = Juzh_Image_Value = Juzh.Control_Value_Set_Images(); ; i = 0; Lin_ L; g = g - 2;
                while (g < 1) { Juzh_Set_Image_Bool[i] = false; g += 1; i += 1; }
                for (; i < 6 & g < 31; i++)
                {
                    L = GetData_Of_Numbers(g);
                    S_Font(Juzh_Pages[i], L
                        , (Juzh_Pages[i].Width / 2) - (Width_Image_For_Lin_In_Softwer_Font(L, (byte)Juzh_Pages[i].Height, false) / 2), 0, false, false);
                    g += 1; Juzh_Set_Image_Bool[i] = true;
                }
                for (; i < 6; i++) Juzh_Set_Image_Bool[i] = false;
                Juzh.Control_Set_Imags();
            }
            void Surhe_Evant_Pages_Images_Now(My_Page P, bool Heg)
            {
                int i;
                if (Heg == true)
                {
                    int j, W;
                    W = 0; Set_S_Font_Now('H', 0, 0, (byte)((P.Height > 255) ? 255 : ((P.Height < 15) ? 20 : P.Height)), true);
                    for (i = 1; i < 115; i++)
                    {
                        j = Width_Image_For_Lin_In_Softwer_Font(Quran_GetData(i, 0), (byte)S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt, true);
                        if (j > W) W = j;
                    }
                    for (i = 0; i < Surhe_Pages.Length; i++)
                        Surhe_Pages[i] = new Bitmap(W + (S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt / 4), S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt);
                }
                else
                {
                    int j, W;
                    W = 0; Set_S_Font_Now('H', 0, 0, 255, true);
                    for (i = 1; i < 115; i++) { j = Width_Image_For_Lin_In_Softwer_Font(Quran_GetData(i, 0), 255, true); if (j > W) W = j; }
                    if (W < P.Width)
                    {
                        for (i = 0; i < Surhe_Pages.Length; i++)
                            Surhe_Pages[i]
                                = new Bitmap(W + (S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt / 4), S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt);
                    }
                    else
                    {
                        j = (P.Width * S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt) / W; W = P.Width;
                        if (j < 20) { j = 20; Set_S_Font_Now('H', 0, 0, 20, true); W = S_F.Horuf[0].G_[0].H.Hrf_Dit.Wig; }
                        for (i = 0; i < Surhe_Pages.Length; i++) Surhe_Pages[i] = new Bitmap(W + (j / 4), j);
                    }
                }
                Surhe.Control_Set_Now_Images(Surhe_Pages);
                i = 0; int g = Surhe_Image_Value = Surhe.Control_Value_Set_Images(); Lin_ L; g = g - 2;
                while (g < 1) { Surhe_Set_Image_Bool[i] = false; g += 1; i += 1; }
                for (; i < 6 & g < 115; i++)
                {
                    L = Quran_GetData(g, 0); Set_S_Font_Now('H', L.L[0].H[0], L.L[0].H[1], (byte)Surhe_Pages[i].Height, true);
                    S_Font(Surhe_Pages[i], L
                        , (Surhe_Pages[i].Width / 2) - (Width_Image_For_Lin_In_Softwer_Font(L, (byte)Surhe_Pages[i].Height, true) / 2)
                        , S_F.Horuf[L.L[0].H[0]].G_[L.L[0].H[1]].H.Hrf_Dit.y_T, true, false);
                    g += 1; Surhe_Set_Image_Bool[i] = true;
                }
                for (; i < 6; i++) Surhe_Set_Image_Bool[i] = false;
                Surhe.Control_Set_Imags();
            }
            void Nzul_Evant_Pages_Images_Now(My_Page P, bool Heg)
            {
                int i, j; Set_S_Font_Now('H', 0, 0, (byte)((P.Height > 255) ? 255 : ((P.Height < 15) ? 20 : P.Height)), false);
                Quran.A A = Quran_.GetData(Surhe_n.i, 0); Lin_ L;
                L = new Lin_(new Harf_[] { new Harf_(new byte[] { 42, 2 }), new Harf_(new byte[] { 38, 3 }), new Harf_(new byte[] { 48, 1 }) });
                i = Width_Image_For_Lin_In_Softwer_Font(L, (byte)S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt, true);
                L = new Lin_(new Harf_[] { new Harf_(new byte[] { 42, 2 }), new Harf_(new byte[] { 21, 1 })
                    ,new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 48, 1 }) });
                j = Width_Image_For_Lin_In_Softwer_Font(L, (byte)S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt, true);
                Nzul_Page = new Bitmap((((i > j)) ? i : j) + (S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt / 4), S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg);
                Nzul.No_Control_Set_Now_Images(Nzul_Page);
                L = (A.Ayhe[A.L[0], 0] == 1) ?
                    new Lin_(new Harf_[] { new Harf_(new byte[] { 42, 2 }), new Harf_(new byte[] { 38, 3 }), new Harf_(new byte[] { 48, 1 }) })
                    :
                    new Lin_(new Harf_[] { new Harf_(new byte[] { 42, 2 }), new Harf_(new byte[] { 21, 1 })
                    ,new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 48, 1 }) })
                    ;
                S_Font(Nzul_Page, L, (Nzul_Page.Width / 2) + (Width_Image_For_Lin_In_Softwer_Font(L, (byte)Nzul_Page.Height, false) / 2)
                    , 0, false, true); Nzul.No_Control_Set_Imags();
            }
            void Ayhe_Evant_Pages_Images_Now(My_Page P, bool Heg)
            {
                int i;
                if (Heg == true)
                {
                    int j, W;
                    W = 0; Set_S_Font_Now('H', 0, 0, (byte)((P.Height > 255) ? 255 : ((P.Height < 15) ? 15 : P.Height)), false);
                    for (i = 0; i < 10; i++)
                    {
                        j = Width_Image_For_Lin_In_Softwer_Font(GetData_Of_Numbers(i), (byte)S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg, false);
                        if (j > W) W = j;
                    }
                    W = W * 4; for (i = 0; i < Ayhe_Pages.Length; i++) Ayhe_Pages[i] = new Bitmap(W, S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg);
                }
                else
                {
                    int j, W;
                    W = 0; Set_S_Font_Now('H', 0, 0, 255, true);
                    for (i = 0; i < 10; i++) { j = Width_Image_For_Lin_In_Softwer_Font(GetData_Of_Numbers(i), 255, true); if (j > W) W = j; }
                    W = W * 4;
                    if (W < P.Width) { for (i = 0; i < Ayhe_Pages.Length; i++) Ayhe_Pages[i] = new Bitmap(W, S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg); }
                    else
                    {
                        j = (P.Width * S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg) / W; W = P.Width;
                        if (j < 15) { j = 15; Set_S_Font_Now('H', 0, 0, 15, false); W = S_F.Horuf[0].G_[0].H.Hrf_Dit.Wig * 4; }
                        for (i = 0; i < Ayhe_Pages.Length; i++) Ayhe_Pages[i] = new Bitmap(W, j);
                    }
                }
                Ayhe.Control_Set_Now_Images(Ayhe_Pages);
                Quran.A A = Quran_.GetData(Surhe_n.i, 0); Lin_ L = GetData_Of_Numbers(A.L[1]);
                S_Font(Ayhe_Pages[6], L, (Ayhe_Pages[6].Width / 2) - (Width_Image_For_Lin_In_Softwer_Font(L, (byte)Ayhe_Pages[6].Height, false) / 2)
                    , 0, false, false);
                int g = Ayhe_Image_Value = Ayhe.Control_Value_Set_Images(); i = 0; g = g - 2;
                while (g < 0) { Ayhe_Set_Image_Bool[i] = false; g += 1; i += 1; }
                for (; i < 6 & g <= Ayhe_n_Max.i; i++)
                {
                    L = GetData_Of_Numbers(g);
                    S_Font(Ayhe_Pages[i], L
                        , (Ayhe_Pages[i].Width / 2) - (Width_Image_For_Lin_In_Softwer_Font(L, (byte)Ayhe_Pages[i].Height, false) / 2), 0, false, false);
                    g += 1; Ayhe_Set_Image_Bool[i] = true;
                }
                for (; i < 6; i++) Ayhe_Set_Image_Bool[i] = false;
                Ayhe.Control_Set_Imags();
            }
            //------------------------------------// Keep on
            int Juzh_Image_Value = -6, Surhe_Image_Value = -6, Ayhe_Image_Value = -6;
            void Juzh_Evant_Cange_Value(My_Page P)
            {
                int i = 1; Quran.A A = Quran_.GetData(i, 0);
                while (Juzh_n.i > A.Ayhe[A.L[0], 1] & i < 100) { i += 1; A = Quran_.GetData(i, 0); }
                if (Juzh_n.i < A.Ayhe[A.L[0], 1]) i = i - 1; Surhe.Control_Set_Value(i);
            }
            void Juzh_Evant_Set_Image(My_Page P)
            {
                int g = Juzh.Control_Value_Set_Images();
                if (g != Juzh_Image_Value)
                {
                    Juzh_Image_Value = g; int i = 0; Lin_ L; g = g - 2;
                    while (g < 1) { Juzh_Set_Image_Bool[i] = false; g += 1; i += 1; }
                    for (; i < 6 & g < 31; i++)
                    {
                        L = GetData_Of_Numbers(g);
                        S_Font(Juzh_Pages[i], L
                            , (Juzh_Pages[i].Width / 2) - (Width_Image_For_Lin_In_Softwer_Font(L, (byte)Juzh_Pages[i].Height, false) / 2), 0, false, false);
                        g += 1; Juzh_Set_Image_Bool[i] = true;
                    }
                    for (; i < 6; i++) Juzh_Set_Image_Bool[i] = false;
                }
                Juzh.Control_Set_Imags();
            }
            void Juzh_Evant_Eqval(My_Page P)
            {
                int g = Juzh_Image_Value = Juzh.Control_Value_Set_Images(); ; int i = 0; Lin_ L; g = g - 2;
                while (g < 1) { Juzh_Set_Image_Bool[i] = false; g += 1; i += 1; }
                for (; i < 6 & g < 31; i++)
                {
                    L = GetData_Of_Numbers(g);
                    S_Font(Juzh_Pages[i], L
                        , (Juzh_Pages[i].Width / 2) - (Width_Image_For_Lin_In_Softwer_Font(L, (byte)Juzh_Pages[i].Height, false) / 2), 0, false, false);
                    g += 1; Juzh_Set_Image_Bool[i] = true;
                }
                for (; i < 6; i++) Juzh_Set_Image_Bool[i] = false;
                Juzh.Control_Set_Imags();
            }
            void Surhe_Evant_Cange_Value(My_Page P) { Quran.A A = Quran_.GetData(Surhe_n.i, 0); Juzh.Control_Set_Value(A.Ayhe[A.L[0], 1]); }
            void Surhe_Evant_Set_Image(My_Page P)
            {
                int g = Surhe.Control_Value_Set_Images();
                if (g != Surhe_Image_Value)
                {
                    Surhe_Image_Value = g; int i = 0; Lin_ L; g = g - 2;
                    while (g < 1) { Surhe_Set_Image_Bool[i] = false; g += 1; i += 1; }
                    for (; i < 6 & g < 115; i++)
                    {
                        L = Quran_GetData(g, 0); Set_S_Font_Now('H', L.L[0].H[0], L.L[0].H[1], (byte)Surhe_Pages[i].Height, true);
                        S_Font(Surhe_Pages[i], L, (Surhe_Pages[i].Width / 2) - (Width_Image_For_Lin_In_Softwer_Font(L, (byte)Surhe_Pages[i].Height, true) / 2)
                            , S_F.Horuf[L.L[0].H[0]].G_[L.L[0].H[1]].H.Hrf_Dit.y_T, true, false);
                        g += 1; Surhe_Set_Image_Bool[i] = true;
                    }
                    for (; i < 6; i++) Surhe_Set_Image_Bool[i] = false;
                }
                Surhe.Control_Set_Imags();
            }
            void Surhe_Evant_Eqval(My_Page P)
            {
                int i = 0, g = Surhe_Image_Value = Surhe.Control_Value_Set_Images(); Lin_ L; g = g - 2;
                while (g < 1) { Surhe_Set_Image_Bool[i] = false; g += 1; i += 1; }
                for (; i < 6 & g < 115; i++)
                {
                    L = Quran_GetData(g, 0); Set_S_Font_Now('H', L.L[0].H[0], L.L[0].H[1], (byte)Surhe_Pages[i].Height, true);
                    S_Font(Surhe_Pages[i], L
                        , (Surhe_Pages[i].Width / 2) - (Width_Image_For_Lin_In_Softwer_Font(L, (byte)Surhe_Pages[i].Height, true) / 2)
                        , S_F.Horuf[L.L[0].H[0]].G_[L.L[0].H[1]].H.Hrf_Dit.y_T, true, false);
                    g += 1; Surhe_Set_Image_Bool[i] = true;
                }
                for (; i < 6; i++) Surhe_Set_Image_Bool[i] = false;
                Surhe.Control_Set_Imags();
                /////////////////
                Quran.A A = Quran_.GetData(Surhe_n.i, 0);
                L = (A.Ayhe[A.L[0], 0] == 1) ?
                    new Lin_(new Harf_[] { new Harf_(new byte[] { 42, 2 }), new Harf_(new byte[] { 38, 3 }), new Harf_(new byte[] { 48, 1 }) })
                    :
                    new Lin_(new Harf_[] { new Harf_(new byte[] { 42, 2 }), new Harf_(new byte[] { 21, 1 })
                    ,new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 48, 1 }) })
                    ;
                S_Font(Nzul_Page, L, (Nzul_Page.Width / 2) + (Width_Image_For_Lin_In_Softwer_Font(L, (byte)Nzul_Page.Height, false) / 2)
                    , 0, false, true); Nzul.No_Control_Set_Imags();
                L = GetData_Of_Numbers(A.L[1]);
                S_Font(Ayhe_Pages[6], L, (Ayhe_Pages[6].Width / 2) - (Width_Image_For_Lin_In_Softwer_Font(L, (byte)Ayhe_Pages[6].Height, false) / 2)
                    , 0, false, false);
                Ayhe_n_Max.i = A.L[1]; if (Ayhe_n.i > Ayhe_n_Max.i) Ayhe_n.i = Ayhe_n_Max.i; Ayhe.Control_Set_Value(Ayhe_n.i);
            }
            void Ayhe_Evant_Set_Image(My_Page P)
            {
                int g = Ayhe.Control_Value_Set_Images();
                if (g != Ayhe_Image_Value)
                {
                    Ayhe_Image_Value = g; int i = 0; Lin_ L; g = g - 2;
                    while (g < 0) { Ayhe_Set_Image_Bool[i] = false; g += 1; i += 1; }
                    for (; i < 6 & g <= Ayhe_n_Max.i; i++)
                    {
                        L = GetData_Of_Numbers(g);
                        S_Font(Ayhe_Pages[i], L
                            , (Ayhe_Pages[i].Width / 2) - (Width_Image_For_Lin_In_Softwer_Font(L, (byte)Ayhe_Pages[i].Height, false) / 2), 0, false, false);
                        g += 1; Ayhe_Set_Image_Bool[i] = true;
                    }
                    for (; i < 6; i++) Ayhe_Set_Image_Bool[i] = false;
                }
                Ayhe.Control_Set_Imags();
            }
            void Ayhe_Evant_Eqval(My_Page P)
            {
                int g = Ayhe_Image_Value = Ayhe.Control_Value_Set_Images(); int i = 0; Lin_ L; g = g - 2;
                while (g < 0) { Ayhe_Set_Image_Bool[i] = false; g += 1; i += 1; }
                for (; i < 6 & g <= Ayhe_n_Max.i; i++)
                {
                    L = GetData_Of_Numbers(g);
                    S_Font(Ayhe_Pages[i], L
                        , (Ayhe_Pages[i].Width / 2) - (Width_Image_For_Lin_In_Softwer_Font(L, (byte)Ayhe_Pages[i].Height, false) / 2), 0, false, false);
                    g += 1; Ayhe_Set_Image_Bool[i] = true;
                }
                for (; i < 6; i++) Ayhe_Set_Image_Bool[i] = false;
                Ayhe.Control_Set_Imags();
                ///////////////
                if (Ayhe_Tx_I == null) { Ayhe_Tx.Txt_WE_Sent_Evant(); }
                else
                {
                    if (Quran_.GetData(Surhe_n.i, 0).L[1] == Ayhe_n_Max.i)
                    {
                        if (Ayhe_n.i == 0)
                        { if (Surhe_n.i > 1 & Surhe_n.i != 9) { Data_Ayhe = Quran_GetData(0, 2); } else { Data_Ayhe = Quran_GetData(0, 1); } }
                        else { Data_Ayhe = Quran_GetData(Surhe_n.i, Ayhe_n.i); }
                    }
                    Write_Quran();
                }
                if (Tarjume_I == null) { Tarjumhe.Txt_NS_Sent_Evant(); } else { Write_Tarjumhe(); }
                if (Tafsir_I == null) { Tafsir.Txt_NS_Sent_Evant(); }
                else
                {

                    Write_Tafsir(false);
                }
            }
            //------------------------------------// Quran
            Ayhe_Tx_Objects Ayhe_Tx_Objs = new Ayhe_Tx_Objects(); Lin_ Data_Ayhe;
            void Ayhe_Tx_Evant_Set_Image(My_Page P)
            {
                Ayhe_Tx_I = new Bitmap(P.Width, P.Height); int i;
                for (i = 0; i < Ayhe_Tx_Objs.Points.Length; i++)
                {
                    Ayhe_Tx_Objs.Points[i] = new Point(((Ayhe_Tx_I.Height * 3) / 2) - ((Ayhe_Tx_I.Height / 10) * i)
                        , (int)(((5 + (2 * i)) * (1 - Math.Sin(1.57079632679 + ((1.57079632679 * i) / 10))))));
                    Ayhe_Tx_Objs.S_H[i] = (double)(1.00 - ((Math.Sin((1.5708 * i) / 15.00) * 6.00) / 7.00));
                }
                Ayhe_Tx_Objs.X_H = ((Ayhe_Tx_I.Height * 3) / 2); Ayhe_Tx_Objs.X_E = Ayhe_Tx_I.Width - 1 - Ayhe_Tx_Objs.X_H;
                Ayhe_Tx_Objs.X_M = Ayhe_Tx_I.Width / 2;
                if (Quran_.GetData(Surhe_n.i, 0).L[1] == Ayhe_n_Max.i)
                {
                    if (Ayhe_n.i == 0)
                    { if (Surhe_n.i > 1 & Surhe_n.i != 9) { Data_Ayhe = Quran_GetData(0, 2); } else { Data_Ayhe = Quran_GetData(0, 1); } }
                    else { Data_Ayhe = Quran_GetData(Surhe_n.i, Ayhe_n.i); }
                }
                Write_Quran();
            }
            void Write_Quran()
            {
                Ayhe_Tx.Txt_WE_Control_Vlume_Double = 0;
                int o, x, Long_M_to_HE = Ayhe_Tx_Objs.X_E - Ayhe_Tx_Objs.X_M - 50;
                o = Data_Ayhe.L.Length - 1; x = Q_F.Horuf[Data_Ayhe.L[o].H[0]].G_[Data_Ayhe.L[o].H[1]].H.Hrf_Dit.Wig;
                while (x < Long_M_to_HE & o > (Data_Ayhe.L.Length / 2))
                { o = o - 1; x += Q_F.Horuf[Data_Ayhe.L[o].H[0]].G_[Data_Ayhe.L[o].H[1]].H.Hrf_Dit.Wig; }
                Ayhe_Tx_Objs.Harf_E = o;
                o = 0; x = Q_F.Horuf[Data_Ayhe.L[o].H[0]].G_[Data_Ayhe.L[o].H[1]].H.Hrf_Dit.Wig;
                while (x < Long_M_to_HE & o < (Data_Ayhe.L.Length / 2))
                {
                    o = o + 1;
                    x += Q_F.Horuf[Data_Ayhe.L[o].H[0]].G_[Data_Ayhe.L[o].H[1]].H.Hrf_Dit.Wig;
                }
                Ayhe_Tx_Objs.Harf_H = o; if (Ayhe_Tx_Objs.Harf_H > Ayhe_Tx_Objs.Harf_E) Ayhe_Tx_Objs.Harf_H = Ayhe_Tx_Objs.Harf_E;
                Ayhe_Tx_Objs.Harf_ = Ayhe_Tx_Objs.Harf_E; Ayhe_Tx_Objs.Harf_Timer = Ayhe_Tx_Objs.Harf_; Ayhe_Tx_Objs.X_ = Ayhe_Tx_Objs.X_M;
                Timer_Quran.Enabled = true;
            }
            void Timer_Quran_Tick(object sender, EventArgs e)
            {
                int i;
                if (Ayhe_Tx_Objs.Harf_Timer < Ayhe_Tx_Objs.Harf_)
                {
                    i = (Ayhe_Tx_Objs.Harf_ - Ayhe_Tx_Objs.Harf_Timer);
                    if (i < 2) i = 3; else if (i < 150) i = 3 + (int)(100 * Math.Sin(((1.5708 * i) / 150))); else i = 103; Ayhe_Tx_Objs.X_ -= i;
                    while ((Ayhe_Tx_Objs.X_M - Ayhe_Tx_Objs.X_)
                        >= Q_F.Horuf[Data_Ayhe.L[Ayhe_Tx_Objs.Harf_Timer].H[0]].G_[Data_Ayhe.L[Ayhe_Tx_Objs.Harf_Timer].H[1]].H.Hrf_Dit.Wig)
                    {
                        Ayhe_Tx_Objs.X_ = Ayhe_Tx_Objs.X_
                            + Q_F.Horuf[Data_Ayhe.L[Ayhe_Tx_Objs.Harf_Timer].H[0]].G_[Data_Ayhe.L[Ayhe_Tx_Objs.Harf_Timer].H[1]].H.Hrf_Dit.Wig;
                        Ayhe_Tx_Objs.Harf_Timer += 1;
                    }
                }
                else if (Ayhe_Tx_Objs.Harf_Timer > Ayhe_Tx_Objs.Harf_)
                {
                    i = (Ayhe_Tx_Objs.Harf_Timer - Ayhe_Tx_Objs.Harf_);
                    if (i < 2) i = 3; else if (i < 150) i = 3 + (int)(100 * Math.Sin(((1.5708 * i) / 150))); else i = 103; Ayhe_Tx_Objs.X_ += i;
                    while ((Ayhe_Tx_Objs.X_ - Ayhe_Tx_Objs.X_M)
                        >= Q_F.Horuf[Data_Ayhe.L[Ayhe_Tx_Objs.Harf_Timer - 1].H[0]].G_[Data_Ayhe.L[Ayhe_Tx_Objs.Harf_Timer - 1].H[1]].H.Hrf_Dit.Wig)
                    {
                        Ayhe_Tx_Objs.Harf_Timer -= 1;
                        Ayhe_Tx_Objs.X_ = Ayhe_Tx_Objs.X_
                            - Q_F.Horuf[Data_Ayhe.L[Ayhe_Tx_Objs.Harf_Timer].H[0]].G_[Data_Ayhe.L[Ayhe_Tx_Objs.Harf_Timer].H[1]].H.Hrf_Dit.Wig;
                    }
                }
                Q_Font(Ayhe_Tx_I, Data_Ayhe, Ayhe_Tx_Objs); Ayhe_Tx.Txt_WE_Set_Imags(Ayhe_Tx_I);
                if (Ayhe_Tx_Objs.Harf_Timer == Ayhe_Tx_Objs.Harf_) { Timer_Quran.Enabled = false; }
            }
            void Ayhe_Tx_Event_Left(My_Page P)
            {
                if (Ayhe_Tx_Objs.Harf_ < Ayhe_Tx_Objs.Harf_E)
                {
                    Ayhe_Tx_Objs.Harf_ += 1; Timer_Quran.Enabled = true;
                    Ayhe_Tx.Txt_WE_Control_Vlume_Double
                        = Taqsim(Ayhe_Tx_Objs.Harf_ - Ayhe_Tx_Objs.Harf_E, Ayhe_Tx_Objs.Harf_H - Ayhe_Tx_Objs.Harf_E);
                }
            }
            void Ayhe_Tx_Event_Right(My_Page P)
            {
                if (Ayhe_Tx_Objs.Harf_ > Ayhe_Tx_Objs.Harf_H)
                {
                    Ayhe_Tx_Objs.Harf_ -= 1; Timer_Quran.Enabled = true;
                    Ayhe_Tx.Txt_WE_Control_Vlume_Double
                        = Taqsim(Ayhe_Tx_Objs.Harf_ - Ayhe_Tx_Objs.Harf_E, Ayhe_Tx_Objs.Harf_H - Ayhe_Tx_Objs.Harf_E);
                }
            }
            void Ayhe_Tx_EventMove(My_Page P)
            { Ayhe_Tx_Objs.Harf_ = Ayhe_Tx.Txt_WE_of_Control_Get(Ayhe_Tx_Objs.Harf_E, Ayhe_Tx_Objs.Harf_H); Timer_Quran.Enabled = true; }
            double Taqsim(double a, double b) { return (double)(a / b); }
            //------------------------------------// Tarjumhe
            Servis_Objects Tarjumhe_Obj = new Servis_Objects(); Text_ Data_Tarjumhe;
            void Tarjumhe_Evant_Set_Image(My_Page P)
            { Tarjume_I = new Bitmap(P.Width, P.Height); Tarjumhe_Obj.Y_ = Tarjumhe_Obj.Y_M; Write_Tarjumhe(); }
            void Write_Tarjumhe()
            {
                if (Ayhe_n.i == 0)
                {
                    if (Surhe_n.i > 1 & Surhe_n.i != 9)
                    {
                        Data_Tarjumhe = FileTxt_GetData(0, 2, Tarjume_I.Width - (Servis_Font_Heg / 2), URL_Tarjumhe_Texts[Tarjumhe_n.i]);
                    }
                    else
                    {
                        Data_Tarjumhe = FileTxt_GetData(0, 1, Tarjume_I.Width - (Servis_Font_Heg / 2), URL_Tarjumhe_Texts[Tarjumhe_n.i]);
                    }
                }
                else
                {
                    Data_Tarjumhe
                        = FileTxt_GetData(Surhe_n.i, Ayhe_n.i, Tarjume_I.Width - (Servis_Font_Heg / 2), URL_Tarjumhe_Texts[Tarjumhe_n.i]);
                }
                Tarjumhe_Obj.Y_M = (Tarjume_I.Height / 2)
                    - ((((Data_Tarjumhe.Hrkt == true) ? T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt :
                    (T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg + ((T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt - T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg) / 2)))) / 2);
                Tarjumhe_Obj.Lin_n = (Tarjumhe_Obj.Y_M / ((Data_Tarjumhe.Hrkt == true) ? T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt :
                    (T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg + ((T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt - T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg) / 2))));
                if (Tarjumhe_Obj.Lin_n >= Data_Tarjumhe.L_S.Length) Tarjumhe_Obj.Lin_n = Data_Tarjumhe.L_S.Length - 1;
                Tarjumhe_Obj.Lin_Timer = Tarjumhe_Obj.Lin_n;
                Tarjumhe.Txt_NS_Control_Vlume_Double = (Data_Tarjumhe.L_S.Length > 1) ? Taqsim(Tarjumhe_Obj.Lin_n, Data_Tarjumhe.L_S.Length - 1) : 0;
                Timer_Tarjumhe.Enabled = true;
            }
            void Timer_Tarjumhe_Tick(object sender, EventArgs e)
            {
                int i;
                if (Tarjumhe_Obj.Lin_n > Tarjumhe_Obj.Lin_Timer)
                {
                    byte H = (byte)((Data_Tarjumhe.Hrkt == true) ? T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt :
                    (T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg + ((T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt - T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg) / 2)));
                    i = (Tarjumhe_Obj.Lin_n - Tarjumhe_Obj.Lin_Timer);
                    if (i < 1) i = 3; else if (i < 7) i = 3 + (int)(H * Math.Sin(((1.5708 * i) / 7))); else i = H + 3;
                    Tarjumhe_Obj.Y_ -= i;
                    while ((Tarjumhe_Obj.Y_M - Tarjumhe_Obj.Y_) >= H)
                    { Tarjumhe_Obj.Y_ += H; Tarjumhe_Obj.Lin_Timer += 1; }
                }
                else if (Tarjumhe_Obj.Lin_n < Tarjumhe_Obj.Lin_Timer)
                {
                    byte H = (byte)((Data_Tarjumhe.Hrkt == true) ? T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt :
                    (T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg + ((T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt - T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg) / 2)));
                    i = (Tarjumhe_Obj.Lin_Timer - Tarjumhe_Obj.Lin_n);
                    if (i < 1) i = 3; else if (i < 7) i = 3 + (int)(H * Math.Sin(((1.5708 * i) / 7))); else i = H + 3;
                    Tarjumhe_Obj.Y_ += i;
                    while ((Tarjumhe_Obj.Y_ - Tarjumhe_Obj.Y_M) >= H)
                    { Tarjumhe_Obj.Y_ -= H; Tarjumhe_Obj.Lin_Timer -= 1; }
                }
                else if (Tarjumhe_Obj.Y_ < Tarjumhe_Obj.Y_M)
                { i = (Tarjumhe_Obj.Y_M - Tarjumhe_Obj.Y_); if (i > 2) Tarjumhe_Obj.Y_ += 3; else Tarjumhe_Obj.Y_ += 1; }
                else if (Tarjumhe_Obj.Y_ > Tarjumhe_Obj.Y_M)
                { i = (Tarjumhe_Obj.Y_ - Tarjumhe_Obj.Y_M); if (i > 2) Tarjumhe_Obj.Y_ -= 3; else Tarjumhe_Obj.Y_ -= 1; }
                else { Timer_Tarjumhe.Enabled = false; }
                Servis_Font(Tarjume_I, Data_Tarjumhe, Tarjumhe_Obj); Tarjumhe.Txt_NS_Set_Imags(Tarjume_I);
            }
            void Tarjumhe_Event_Left(My_Page P)
            {
                if (Tarjumhe_Obj.Lin_n > 0) { Tarjumhe_Obj.Lin_n -= 1; }
                Tarjumhe.Txt_NS_Control_Vlume_Double = (Data_Tarjumhe.L_S.Length > 1) ? Taqsim(Tarjumhe_Obj.Lin_n, Data_Tarjumhe.L_S.Length - 1) : 0;
                Timer_Tarjumhe.Enabled = true;
            }
            void Tarjumhe_Event_Right(My_Page P)
            {
                if (Tarjumhe_Obj.Lin_n < (Data_Tarjumhe.L_S.Length - 1)) Tarjumhe_Obj.Lin_n += 1;
                Tarjumhe.Txt_NS_Control_Vlume_Double = (Data_Tarjumhe.L_S.Length > 1) ? Taqsim(Tarjumhe_Obj.Lin_n, Data_Tarjumhe.L_S.Length - 1) : 0;
                Timer_Tarjumhe.Enabled = true;
            }
            void Tarjumhe_EventMove(My_Page P)
            { Tarjumhe_Obj.Lin_n = Tarjumhe.Txt_NS_of_Control_Get(0, Data_Tarjumhe.L_S.Length - 1); Timer_Tarjumhe.Enabled = true; }
            void Tarjumhe_Event_Cange_Name(My_Page P) { Write_Tarjumhe(); }
            //------------------------------------// Tafsir
            Servis_Objects Tafsir_Obj = new Servis_Objects(); Text_ Data_Tafsir; int sur_i = -1, Ayh_i = -1;
            void Tafsir_Evant_Set_Image(My_Page P) { Tafsir_I = new Bitmap(P.Width, P.Height); Tafsir_Obj.Y_ = Tafsir_Obj.Y_M; Write_Tafsir(true); }
            void Write_Tafsir(bool set_Now)
            {
                if (Ayhe_n.i != 0)
                {
                    if (File.Exists((Roor_Url + URL_Tafsir_Texts[Tafsir_n.i]
                        + @"\Harf[" + Surhe_n.i.ToString() + "][" + Ayhe_n.i.ToString() + "]")) == true)
                    {
                        using (StreamReader H = File.OpenText(Roor_Url
                            + URL_Tafsir_Texts[Tafsir_n.i] + @"\Harf[" + Surhe_n.i.ToString() + "][" + Ayhe_n.i.ToString() + "]"))
                        {
                            if (H.ReadLine() == "###")
                            {
                                int i = int.Parse(H.ReadLine());
                                if (Surhe_n.i != sur_i | Ayh_i != i | set_Now == true)
                                { sur_i = Surhe_n.i; Ayh_i = i; set_Now = true; }
                            }
                            else if (Surhe_n.i != sur_i | Ayhe_n.i != Ayh_i | set_Now == true)
                            { sur_i = Surhe_n.i; Ayh_i = Ayhe_n.i; set_Now = true; }

                        }
                        if (set_Now == true)
                        { Data_Tafsir = FileTxt_GetData(sur_i, Ayh_i, Tafsir_I.Width - (Servis_Font_Heg / 2), URL_Tafsir_Texts[Tafsir_n.i]); }
                    }
                    else
                    {
                        sur_i = Surhe_n.i; Ayh_i = Ayhe_n.i; set_Now = true;
                        Data_Tafsir = FileTxt_GetData(Surhe_n.i, Ayhe_n.i, Tafsir_I.Width - (Servis_Font_Heg / 2), URL_Tafsir_Texts[Tafsir_n.i]);
                    }
                }
                else
                {
                    sur_i = Surhe_n.i; Ayh_i = Ayhe_n.i;
                    Data_Tafsir = new Text_(); Data_Tafsir.Hrkt = false; Data_Tafsir.Lft_to_Rit = true; set_Now = true;
                    Data_Tafsir.L_S = new Lin_[] { new Lin_(new Harf_[] { new Harf_(new byte[] { 0, 0 }) }) };
                }
                if (set_Now == true)
                {
                    Tafsir_Obj.Y_M = (Tafsir_I.Height / 2)
                        - ((((Data_Tafsir.Hrkt == true) ? T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt :
                        (T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg + ((T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt - T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg) / 2)))) / 2);
                    Tafsir_Obj.Lin_n = (Tafsir_Obj.Y_M / ((Data_Tafsir.Hrkt == true) ? T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt :
                        (T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg + ((T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt - T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg) / 2))));
                    if (Tafsir_Obj.Lin_n >= Data_Tafsir.L_S.Length) Tafsir_Obj.Lin_n = Data_Tafsir.L_S.Length - 1;
                    Tafsir_Obj.Lin_Timer = Tafsir_Obj.Lin_n;
                    Tafsir.Txt_NS_Control_Vlume_Double = (Data_Tafsir.L_S.Length > 1) ? Taqsim(Tafsir_Obj.Lin_n, Data_Tafsir.L_S.Length - 1) : 0;
                    Timer_Tafsir.Enabled = true;
                }
            }
            void Timer_Tafsir_Tick(object sender, EventArgs e)
            {
                int i;
                if (Tafsir_Obj.Lin_n > Tafsir_Obj.Lin_Timer)
                {
                    byte H = (byte)((Data_Tafsir.Hrkt == true) ? T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt :
                    (T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg + ((T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt - T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg) / 2)));
                    i = (Tafsir_Obj.Lin_n - Tafsir_Obj.Lin_Timer);
                    if (i < 1) i = 3; else if (i < 7) i = 3 + (int)(H * Math.Sin(((1.5708 * i) / 7))); else i = H + 3;
                    Tafsir_Obj.Y_ -= i; while ((Tafsir_Obj.Y_M - Tafsir_Obj.Y_) >= H) { Tafsir_Obj.Y_ += H; Tafsir_Obj.Lin_Timer += 1; }
                }
                else if (Tafsir_Obj.Lin_n < Tafsir_Obj.Lin_Timer)
                {
                    byte H = (byte)((Data_Tafsir.Hrkt == true) ? T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt :
                    (T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg + ((T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt - T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg) / 2)));
                    i = (Tafsir_Obj.Lin_Timer - Tafsir_Obj.Lin_n);
                    if (i < 1) i = 3; else if (i < 7) i = 3 + (int)(H * Math.Sin(((1.5708 * i) / 7))); else i = H + 3;
                    Tafsir_Obj.Y_ += i; while ((Tafsir_Obj.Y_ - Tafsir_Obj.Y_M) >= H) { Tafsir_Obj.Y_ -= H; Tafsir_Obj.Lin_Timer -= 1; }
                }
                else if (Tafsir_Obj.Y_ < Tafsir_Obj.Y_M)
                { i = (Tafsir_Obj.Y_M - Tafsir_Obj.Y_); if (i > 2) Tafsir_Obj.Y_ += 3; else Tafsir_Obj.Y_ += 1; }
                else if (Tafsir_Obj.Y_ > Tafsir_Obj.Y_M)
                { i = (Tafsir_Obj.Y_ - Tafsir_Obj.Y_M); if (i > 2) Tafsir_Obj.Y_ -= 3; else Tafsir_Obj.Y_ -= 1; }
                else { Timer_Tafsir.Enabled = false; }
                Servis_Font(Tafsir_I, Data_Tafsir, Tafsir_Obj); Tafsir.Txt_NS_Set_Imags(Tafsir_I);
            }
            void Tafsir_Event_Left(My_Page P)
            {
                if (Tafsir_Obj.Lin_n > 0) { Tafsir_Obj.Lin_n -= 1; }
                Tafsir.Txt_NS_Control_Vlume_Double = (Data_Tafsir.L_S.Length > 1) ? Taqsim(Tafsir_Obj.Lin_n, Data_Tafsir.L_S.Length - 1) : 0;
                Timer_Tafsir.Enabled = true;
            }
            void Tafsir_Event_Right(My_Page P)
            {
                if (Tafsir_Obj.Lin_n < (Data_Tafsir.L_S.Length - 1)) Tafsir_Obj.Lin_n += 1;
                Tafsir.Txt_NS_Control_Vlume_Double = (Data_Tafsir.L_S.Length > 1) ? Taqsim(Tafsir_Obj.Lin_n, Data_Tafsir.L_S.Length - 1) : 0;
                Timer_Tafsir.Enabled = true;
            }
            void Tafsir_EventMove(My_Page P)
            { Tafsir_Obj.Lin_n = Tafsir.Txt_NS_of_Control_Get(0, Data_Tafsir.L_S.Length - 1); Timer_Tafsir.Enabled = true; }
            void Tafsir_Event_Cange_Name(My_Page P) { Write_Tafsir(true); }
            //-------------------------------------------------------------------// Events
            void Home_Set_Location(My_Page P)
            {
                Back_.Home.Location = Icon_.Home.Location = Home.Location = Home.Home.Home_Get_Point();
                if (Juzh_ON == false) Juzh.Location = Home.Home.Home_Get_Point();
                if (Surhe_ON == false) Surhe.Location = Home.Home.Home_Get_Point();
                if (Nzul_ON == false) Nzul.Location = Home.Home.Home_Get_Point();
                if (Ayhe_ON == false) Ayhe.Location = Home.Home.Home_Get_Point();
                if (Ayhe_TX_ON == false) Ayhe_Tx.Location = Home.Home.Home_Get_Point();
                if (Tarjumhe_ON == false) Tarjumhe.Location = Home.Home.Home_Get_Point();
                if (Tafsir_ON == false) Tafsir.Location = Home.Home.Home_Get_Point();
                if (Player_Quran_P_ON == false) Player_Quran_Panel.Location = Home.Home.Home_Get_Point();
                if (Player_Tarjumhe_P_ON == false) Player_Tarjumhe_Panel.Location = Home.Home.Home_Get_Point();
            }
            void Home_Exit_Home(My_Page P) { Timer_Player.Tick -= Timer_Player_Tick; Application.Exit(); }
            void Evant_Set_Colors(My_Page P)
            {
                Juzh.Control_Set_Color(); Surhe.Control_Set_Color(); Nzul.No_Control_Set_Color(); Ayhe.Control_Set_Color();
                Ayhe_Tx.Txt_WE_Set_Color(); Player_Quran_Panel.Panel_Player_Set_Color(); Player_Tarjumhe_Panel.Panel_Player_Set_Color();
                Tarjumhe.Txt_NS_Set_Color(); Tafsir.Txt_NS_Set_Color();
            }
            void Home_Evant_Set_Names(My_Page P) { Set_Names(); }
            void Evant_Opacity_Back(My_Page P) { Back_.Opacity = Back_.Home.Opacity = Home.Home.Home_Opacity_Back_Control_Vlume_Double; }
            void Evant_Opacity_Icon(My_Page P) { Icon_.Opacity = Icon_.Home.Opacity = Home.Home.Home_Opacity_Icon_Control_Vlume_Double; }
            void Home_Botom_1(My_Page P) { Juzh_ON = Surhe_ON = Nzul_ON = Ayhe_ON = (Ayhe_ON == false) ? true : false; Timer_Load.Enabled = true; }
            void Home_Botom_2(My_Page P) { Ayhe_TX_ON = (Ayhe_TX_ON == false) ? true : false; Timer_Load.Enabled = true; }
            void Home_Botom_3(My_Page P) { Tarjumhe_ON = (Tarjumhe_ON == false) ? true : false; Timer_Load.Enabled = true; }
            void Home_Botom_4(My_Page P) { Tafsir_ON = (Tafsir_ON == false) ? true : false; Timer_Load.Enabled = true; }
            void Home_Botom_5(My_Page P) { Player_Quran_P_ON = (Player_Quran_P_ON == false) ? true : false; Timer_Load.Enabled = true; }
            void Home_Botom_6(My_Page P) { Player_Tarjumhe_P_ON = (Player_Tarjumhe_P_ON == false) ? true : false; Timer_Load.Enabled = true; }
            void Juzh_Close_Controls(My_Page P) { Juzh_ON = false; Timer_Load.Enabled = true; }
            void Surhe_Close_Controls(My_Page P) { Surhe_ON = false; Timer_Load.Enabled = true; }
            void Nzul_Close_Controls(My_Page P) { Nzul_ON = false; Timer_Load.Enabled = true; }
            void Ayhe_Close_Controls(My_Page P) { Ayhe_ON = false; Timer_Load.Enabled = true; }
            void Ayhe_Tx_Close_Controls(My_Page P) { Ayhe_TX_ON = false; Timer_Load.Enabled = true; }
            void Tarjumhe_Close_Controls(My_Page P) { Tarjumhe_ON = false; Timer_Load.Enabled = true; }
            void Tafsir_Close_Controls(My_Page P) { Tafsir_ON = false; Timer_Load.Enabled = true; }
            void Player_Quran_Panel_Close_Controls(My_Page P) { Player_Quran_P_ON = false; Timer_Load.Enabled = true; }
            void Player_Tarjumhe_Panel_Close_Controls(My_Page P) { Player_Tarjumhe_P_ON = false; Timer_Load.Enabled = true; }
            //-------------------------------------------------------------------// Timer Open Forms
            bool Juzh_ON = false, Surhe_ON = false, Nzul_ON = false, Ayhe_ON = false, Ayhe_TX_ON = false, Player_Quran_P_ON = false
                , Player_Tarjumhe_P_ON = false, Tarjumhe_ON = false, Tafsir_ON = false;
            void Timer_Open_Forms(object s, EventArgs e)
            {
                if (Juzh_ON == true) Page_ON_re(Juzh, Juzh_Detail); else Page_OFF_re(Juzh);
                if (Surhe_ON == true) Page_ON_re(Surhe, Surhe_Detail); else Page_OFF_re(Surhe);
                if (Nzul_ON == true) Page_ON_re(Nzul, Nzul_Detail); else Page_OFF_re(Nzul);
                if (Ayhe_ON == true) Page_ON_re(Ayhe, Ayhe_Detail); else Page_OFF_re(Ayhe);
                if (Ayhe_TX_ON == true) Page_ON_re(Ayhe_Tx, Ayhe_Tx_Detail); else Page_OFF_re(Ayhe_Tx);
                if (Player_Quran_P_ON == true) Page_ON_re(Player_Quran_Panel, Player_Quran_Panel_Detail); else Page_OFF_re(Player_Quran_Panel);
                if (Player_Tarjumhe_P_ON == true) Page_ON_re(Player_Tarjumhe_Panel, Player_Tarjumhe_Panel_Detail);
                else Page_OFF_re(Player_Tarjumhe_Panel);
                if (Tarjumhe_ON == true) Page_ON_re(Tarjumhe, Tarjumhe_Detail); else Page_OFF_re(Tarjumhe);
                if (Tafsir_ON == true) Page_ON_re(Tafsir, Tafsir_Detail); else Page_OFF_re(Tafsir);
                if (Page_Dizin_End(Juzh, Juzh_Detail, Juzh_ON) == true & Page_Dizin_End(Surhe, Surhe_Detail, Surhe_ON) == true
                    & Page_Dizin_End(Nzul, Nzul_Detail, Nzul_ON) == true & Page_Dizin_End(Ayhe, Ayhe_Detail, Ayhe_ON) == true
                    & Page_Dizin_End(Ayhe_Tx, Ayhe_Tx_Detail, Ayhe_TX_ON) == true & Page_Dizin_End(Tarjumhe, Tarjumhe_Detail, Tarjumhe_ON) == true
                    & Page_Dizin_End(Tafsir, Tafsir_Detail, Tafsir_ON) == true
                    & Page_Dizin_End(Player_Quran_Panel, Player_Quran_Panel_Detail, Player_Quran_P_ON) == true
                    & Page_Dizin_End(Player_Tarjumhe_Panel, Player_Tarjumhe_Panel_Detail, Player_Tarjumhe_P_ON) == true)
                    Timer_Load.Enabled = false;
            }
            bool Page_Dizin_End(My_Page P, Details_Controls D, bool On_val)
            {
                bool On_ = true;
                if (On_val == true)
                {
                    if (Eq(P.Left, D.This_Point.X) == true) P.Left = D.This_Point.X; else On_ = false;
                    if (Eq(P.Top, D.This_Point.Y) == true) P.Top = D.This_Point.Y; else On_ = false;
                    if (Eq(P.Width, D.This_Size.Width) == true) P.Width = D.This_Size.Width; else On_ = false;
                    if (Eq(P.Height, D.This_Size.Height) == true) P.Height = D.This_Size.Height; else On_ = false;
                }
                else
                {
                    if (Eq(P.Left, Home.Left) == true) P.Left = Home.Left; else On_ = false;
                    if (Eq(P.Top, Home.Top) == true) P.Top = Home.Top; else On_ = false;
                    if (Eq(P.Width, 1) == true) P.Width = 1; else On_ = false;
                    if (Eq(P.Height, 1) == true) P.Height = 1; else On_ = false;
                }
                return On_;
            }
            bool Eq(int x, int y) { x = x - y; if (x < 0) x = -x; if (x < 5) return true; else return false; }
            void Page_ON_re(My_Page P, Details_Controls D)
            {
                P.Left = (P.Left + D.This_Point.X) / 2;
                P.Top = (P.Top + D.This_Point.Y) / 2;
                P.Width = ((P.Width + D.This_Size.Width) / 2); P.Height = ((P.Height + D.This_Size.Height) / 2);
            }
            void Page_OFF_re(My_Page P)
            { P.Left = (P.Left + Home.Left) / 2; P.Top = (P.Top + Home.Top) / 2; P.Width = P.Width / 2; P.Height = P.Height / 2; }
            //-------------------------------------------------------------------// Set Names
            void Set_Names()
            {
                if (Language_n.i == 0)
                {
                }
                else if (Language_n.i == 1)
                {
                    Home_Tab_0_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 12, 2 }), new Harf_(new byte[] { 44, 1 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 23, 0 }), new Harf_(new byte[] { 43, 2 })
                        , new Harf_(new byte[] { 8, 1 }), new Harf_(new byte[] { 42, 2 }), new Harf_(new byte[] { 44, 1 }) }), 41);
                    Home_Tab_1_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 23, 0 }), new Harf_(new byte[] { 44, 0 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 39, 3 })
                        , new Harf_(new byte[] { 44, 1 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 38, 2 })
                        , new Harf_(new byte[] { 8, 1 }), new Harf_(new byte[] { 43, 0 }) }), 41);
                    Home_Tab_2_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 25, 0 }), new Harf_(new byte[] { 42, 2 })
                        , new Harf_(new byte[] { 8, 1 }), new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 44, 1 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 38, 2 }), new Harf_(new byte[] { 8, 1 })
                        , new Harf_(new byte[] { 43, 0 }) }), 41);
                    Home_Tab_3_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 50, 2 }), new Harf_(new byte[] { 44, 1 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 21, 1 })
                        , new Harf_(new byte[] { 8, 0 }), new Harf_(new byte[] { 25, 0 }), new Harf_(new byte[] { 44, 0 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 48, 0 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 45, 1 }), new Harf_(new byte[] { 27, 2 })
                        , new Harf_(new byte[] { 23, 1 }), new Harf_(new byte[] { 8, 0 }), new Harf_(new byte[] { 45, 0 })
                        , new Harf_(new byte[] { 44, 0 }) }), 41);
                    Home_Tab_4_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 40, 2 }), new Harf_(new byte[] { 44, 1 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 12, 2 }), new Harf_(new byte[] { 8, 1 })
                        , new Harf_(new byte[] { 23, 0 }), new Harf_(new byte[] { 44, 0 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 48, 0 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 12, 2 })
                        , new Harf_(new byte[] { 44, 1 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 23, 0 })
                        , new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 8, 1 }), new Harf_(new byte[] { 42, 2 })
                        , new Harf_(new byte[] { 44, 1 }) }), 41);
                    Home_Tab_5_Name = S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {12,2 }) ,new Harf_(new byte[] {45,1 })
                        ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {21,0 }) ,new Harf_(new byte[] {44,0 }) ,new Harf_(new byte[] {0,0 }) 
                        ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {44,0 }) ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {45,0 }) 
                        ,new Harf_(new byte[] {44,0 }) }), 41);
                    Home_Tab_0_1_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 38, 2 }), new Harf_(new byte[] { 43, 3 })
                        , new Harf_(new byte[] { 15, 3 }), new Harf_(new byte[] { 23, 1 }), new Harf_(new byte[] { 45, 0 })
                        , new Harf_(new byte[] { 40, 0 }) }), 41);
                    Home_Tab_0_2_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 37, 2 }), new Harf_(new byte[] { 45, 1 })
                        , new Harf_(new byte[] { 23, 0 }), new Harf_(new byte[] { 50, 2 }), new Harf_(new byte[] { 8, 1 })
                        , new Harf_(new byte[] { 43, 0 }) }), 41);
                    Home_Tab_0_3_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 45, 0 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 23, 0 }), new Harf_(new byte[] { 39, 2 }), new Harf_(new byte[] { 49, 3 })
                        , new Harf_(new byte[] { 24, 1 }), new Harf_(new byte[] { 8, 0 }), new Harf_(new byte[] { 43, 0 }) }), 41);
                    Home_Tab_0_4_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 15, 2 }), new Harf_(new byte[] { 44, 1 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 35, 2 }), new Harf_(new byte[] { 27, 3 })
                        , new Harf_(new byte[] { 48, 3 }), new Harf_(new byte[] { 23, 1 }) }), 41);
                    Home_Tab_0_5_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 21, 0 }), new Harf_(new byte[] { 44, 0 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 39, 3 })
                        , new Harf_(new byte[] { 48, 1 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 37, 2 })
                        , new Harf_(new byte[] { 23, 1 }), new Harf_(new byte[] { 50, 2 }), new Harf_(new byte[] { 8, 1 })
                        , new Harf_(new byte[] { 43, 0 }) }), 41);
                    Home_Tab_0_6_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 21, 0 }), new Harf_(new byte[] { 44, 0 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 39, 3 })
                        , new Harf_(new byte[] { 48, 1 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 45, 0 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 23, 0 }), new Harf_(new byte[] { 39, 2 })
                        , new Harf_(new byte[] { 49, 3 }), new Harf_(new byte[] { 24, 1 }), new Harf_(new byte[] { 8, 0 })
                        , new Harf_(new byte[] { 43, 0 }) }), 41);
                    Home_Tab_1_Back_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 13, 2 }), new Harf_(new byte[] { 28, 3 })
                        , new Harf_(new byte[] { 15, 3 }), new Harf_(new byte[] { 44, 1 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 45, 0 }), new Harf_(new byte[] { 44, 0 }) }), 41);
                    Home_Tab_1_Name_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 8, 1 })
                        , new Harf_(new byte[] { 45, 0 }), new Harf_(new byte[] { 44, 0 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 38, 2 }), new Harf_(new byte[] { 8, 1 }), new Harf_(new byte[] { 43, 0 }) }), 41);
                    Home_Tab_1_Icon_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 21, 0 }), new Harf_(new byte[] { 45, 0 })
                        , new Harf_(new byte[] { 39, 2 }), new Harf_(new byte[] { 42, 3 }), new Harf_(new byte[] { 44, 1 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 38, 2 }), new Harf_(new byte[] { 8, 1 })
                        , new Harf_(new byte[] { 43, 0 }) }), 41);
                    Home_Tab_1_Txt_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 20, 2 }), new Harf_(new byte[] { 8, 1 })
                        , new Harf_(new byte[] { 41, 2 }), new Harf_(new byte[] { 44, 1 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 38, 2 }), new Harf_(new byte[] { 8, 1 }), new Harf_(new byte[] { 43, 0 }) }), 41);
                    Home_Tab_1_Txt_Up_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 20, 2 })
                        , new Harf_(new byte[] { 8, 1 }), new Harf_(new byte[] { 41, 2 }), new Harf_(new byte[] { 44, 1 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 35, 2 }), new Harf_(new byte[] { 33, 3 })
                        , new Harf_(new byte[] { 8, 1 }), new Harf_(new byte[] { 41, 2 }), new Harf_(new byte[] { 44, 1 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 38, 2 }), new Harf_(new byte[] { 8, 1 })
                        , new Harf_(new byte[] { 43, 0 }) }), 41);
                    Home_Tab_1_Texts_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 43, 2 })
                        , new Harf_(new byte[] { 45, 1 }), new Harf_(new byte[] { 27, 2 }), new Harf_(new byte[] { 23, 1 })
                        , new Harf_(new byte[] { 8, 0 }), new Harf_(new byte[] { 45, 0 }), new Harf_(new byte[] { 44, 0 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 38, 2 }), new Harf_(new byte[] { 8, 1 })
                        , new Harf_(new byte[] { 43, 0 }) }), 41);
                    Home_Tab_1_Shafafiat_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 21, 0 })
                        , new Harf_(new byte[] { 48, 2 }), new Harf_(new byte[] { 8, 1 }), new Harf_(new byte[] { 23, 0 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 12, 2 }), new Harf_(new byte[] { 45, 1 })
                        , new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 48, 1 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 13, 2 }), new Harf_(new byte[] { 28, 3 }), new Harf_(new byte[] { 15, 3 })
                        , new Harf_(new byte[] { 44, 1 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 45, 0 })
                        , new Harf_(new byte[] { 44, 0 }) }), 41);
                    Home_Tab_1_Icons_Names[0] = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 43, 2 })
                        , new Harf_(new byte[] { 44, 1 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 39, 2 })
                        , new Harf_(new byte[] { 45, 1 }), new Harf_(new byte[] { 24, 0 }), new Harf_(new byte[] { 21, 0 })
                        , new Harf_(new byte[] { 23, 0 }), new Harf_(new byte[] { 44, 0 }) }), 41);
                    Home_Tab_1_Icons_Names[1] = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 40, 2 })
                        , new Harf_(new byte[] { 44, 1 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 19, 2 })
                        , new Harf_(new byte[] { 8, 1 }), new Harf_(new byte[] { 40, 2 }), new Harf_(new byte[] { 48, 1 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 39, 2 }), new Harf_(new byte[] { 45, 1 })
                        , new Harf_(new byte[] { 24, 0 }), new Harf_(new byte[] { 8, 0 }), new Harf_(new byte[] { 43, 0 }) }), 41);
                    Home_Tab_3_Font_1 = S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {50,2 }) ,new Harf_(new byte[] {8,1 }) 
                        ,new Harf_(new byte[] {48,2 }) ,new Harf_(new byte[] {44,1 }) ,new Harf_(new byte[] {0,0 }) 
                        ,new Harf_(new byte[] {15,0 }) }), 41);
                    Home_Tab_3_Font_2 = S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {45,0 }) ,new Harf_(new byte[] {0,0 }) 
                        ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {39,2 }) ,new Harf_(new byte[] {49,3 }) ,new Harf_(new byte[] {24,1 })
                        ,new Harf_(new byte[] {8,0 }) ,new Harf_(new byte[] {43,0 }) ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {45,0 }) 
                        ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {3,0 }) ,new Harf_(new byte[] {3,0 }) ,new Harf_(new byte[] {3,0 }) })
                        , 41);
                }
                else if (Language_n.i == 2)
                {
                    Home_Tab_0_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 12, 2 }), new Harf_(new byte[] { 23, 1 })
                        , new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 8, 1 }), new Harf_(new byte[] { 42, 2 })
                        , new Harf_(new byte[] { 44, 1 }) }), 41);
                    Home_Tab_1_Name = S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {43,2 }) 
                        ,new Harf_(new byte[] {39,3 }) ,new Harf_(new byte[] {44,3 }) ,new Harf_(new byte[] {8,1 }) }), 41);
                    Home_Tab_2_Name = S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {25,0 }) ,new Harf_(new byte[] {12,2 })
                        ,new Harf_(new byte[] {8,1 }) ,new Harf_(new byte[] {43,0 }) }), 41);
                    Home_Tab_3_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 8, 0 }), new Harf_(new byte[] { 43, 2 })
                        , new Harf_(new byte[] { 21, 1 }), new Harf_(new byte[] { 8, 0 }), new Harf_(new byte[] { 25, 0 })
                        , new Harf_(new byte[] { 44, 0 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 48, 0 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 45, 1 })
                        , new Harf_(new byte[] { 28, 2 }), new Harf_(new byte[] { 15, 3 }), new Harf_(new byte[] { 44, 1 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 44, 2 }), new Harf_(new byte[] { 8, 1 }) }), 41);
                    Home_Tab_4_Name = S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {17,2 }) ,new Harf_(new byte[] {25,1 }) 
                        ,new Harf_(new byte[] {50,2 }) ,new Harf_(new byte[] {48,3 }) ,new Harf_(new byte[] {8,1 }) 
                        ,new Harf_(new byte[] {15,0 }) }), 41);
                    Home_Tab_5_Name = S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {20,2 }) ,new Harf_(new byte[] {23,1 }) 
                        ,new Harf_(new byte[] {45,0 }) ,new Harf_(new byte[] {17,0 }) }), 41);
                    Home_Tab_0_1_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 38, 2 }), new Harf_(new byte[] { 43, 3 })
                        , new Harf_(new byte[] { 15, 3 }), new Harf_(new byte[] { 23, 1 }), new Harf_(new byte[] { 45, 0 })
                        , new Harf_(new byte[] { 40, 0 }) }), 41);
                    Home_Tab_0_2_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 37, 2 }), new Harf_(new byte[] { 23, 1 })
                        , new Harf_(new byte[] { 11, 0 }), new Harf_(new byte[] { 43, 0 }) }), 41);
                    Home_Tab_0_3_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 15, 2 }), new Harf_(new byte[] { 23, 1 })
                        , new Harf_(new byte[] { 17, 2 }), new Harf_(new byte[] { 42, 3 }), new Harf_(new byte[] { 44, 1 }) }), 41);
                    Home_Tab_0_4_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 15, 2 }), new Harf_(new byte[] { 35, 3 })
                        , new Harf_(new byte[] { 27, 3 }), new Harf_(new byte[] { 48, 3 }), new Harf_(new byte[] { 23, 1 }) }), 41);
                    Home_Tab_0_5_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 13, 2 }), new Harf_(new byte[] { 20, 3 })
                        , new Harf_(new byte[] { 28, 1 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 37, 2 })
                        , new Harf_(new byte[] { 23, 1 }), new Harf_(new byte[] { 11, 0 }), new Harf_(new byte[] { 43, 0 }) }), 41);
                    Home_Tab_0_6_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 13, 2 }), new Harf_(new byte[] { 20, 3 })
                        , new Harf_(new byte[] { 28, 1 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 15, 2 })
                        , new Harf_(new byte[] { 23, 1 }), new Harf_(new byte[] { 17, 2 }), new Harf_(new byte[] { 42, 3 })
                        , new Harf_(new byte[] { 44, 1 }) }), 41);
                    Home_Tab_1_Back_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 13, 2 }), new Harf_(new byte[] { 27, 1 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 25, 0 }), new Harf_(new byte[] { 42, 2 })
                        , new Harf_(new byte[] { 48, 3 }), new Harf_(new byte[] { 43, 3 }), new Harf_(new byte[] { 44, 1 }) }), 41);
                    Home_Tab_1_Name_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 8, 1 })
                        , new Harf_(new byte[] { 42, 2 }), new Harf_(new byte[] { 44, 3 }), new Harf_(new byte[] { 8, 1 }) }), 41);
                    Home_Tab_1_Icon_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 11, 0 }), new Harf_(new byte[] { 48, 2 })
                        , new Harf_(new byte[] { 38, 3 }), new Harf_(new byte[] { 43, 3 }), new Harf_(new byte[] { 44, 3 })
                        , new Harf_(new byte[] { 8, 1 }) }), 41);
                    Home_Tab_1_Txt_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 39, 2 }), new Harf_(new byte[] { 22, 1 })
                        , new Harf_(new byte[] { 48, 2 }), new Harf_(new byte[] { 43, 3 }), new Harf_(new byte[] { 44, 1 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 44, 2 }), new Harf_(new byte[] { 8, 1 }) }), 41);
                    Home_Tab_1_Txt_Up_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 39, 2 })
                        , new Harf_(new byte[] { 22, 1 }), new Harf_(new byte[] { 48, 2 }), new Harf_(new byte[] { 43, 3 })
                        , new Harf_(new byte[] { 44, 1 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 44, 2 })
                        , new Harf_(new byte[] { 8, 1 }), new Harf_(new byte[] { 48, 0 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 35, 2 }), new Harf_(new byte[] { 33, 3 })
                        , new Harf_(new byte[] { 8, 1 }), new Harf_(new byte[] { 40, 0 }) }), 41);
                    Home_Tab_1_Texts_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 45, 1 })
                        , new Harf_(new byte[] { 28, 2 }), new Harf_(new byte[] { 15, 3 }), new Harf_(new byte[] { 44, 1 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 44, 2 }), new Harf_(new byte[] { 8, 1 }) }), 41);
                    Home_Tab_1_Shafafiat_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 28, 2 })
                        , new Harf_(new byte[] { 35, 3 }), new Harf_(new byte[] { 8, 1 }), new Harf_(new byte[] { 35, 2 })
                        , new Harf_(new byte[] { 48, 3 }), new Harf_(new byte[] { 15, 1 }) }), 41);
                    Home_Tab_1_Icons_Names[0] = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 16, 2 })
                        , new Harf_(new byte[] { 8, 1 }), new Harf_(new byte[] { 12, 2 }), new Harf_(new byte[] { 15, 1 }) }), 41);
                    Home_Tab_1_Icons_Names[1] = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 13, 2 })
                        , new Harf_(new byte[] { 45, 1 }), new Harf_(new byte[] { 48, 2 }), new Harf_(new byte[] { 8, 1 }) }), 41);
                    Home_Tab_3_Font_1 = S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {11,0 }) ,new Harf_(new byte[] {48,2 })
                        ,new Harf_(new byte[] {44,1 }) }), 41);
                    Home_Tab_3_Font_2 = S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {15,2 }) ,new Harf_(new byte[] {23,1 }) 
                        ,new Harf_(new byte[] {17,2 }) ,new Harf_(new byte[] {42,3 }) ,new Harf_(new byte[] {44,1 }) ,new Harf_(new byte[] {0,0 }) 
                        ,new Harf_(new byte[] {45,0 }) ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {3,0 }) ,new Harf_(new byte[] {3,0 }) 
                        ,new Harf_(new byte[] {3,0 }) }), 41);
                }
                else
                {
                    Home_Tab_0_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 110, 0 }), new Harf_(new byte[] { 97, 0 })
                        , new Harf_(new byte[] { 115, 0 }), new Harf_(new byte[] { 112, 0 }), new Harf_(new byte[] { 98, 0 })
                        , new Harf_(new byte[] { 107, 0 }), new Harf_(new byte[] { 85, 0 }) }), 41);
                    Home_Tab_1_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 111, 0 }), new Harf_(new byte[] { 110, 0 })
                        , new Harf_(new byte[] { 107, 0 }), new Harf_(new byte[] { 104, 0 }), new Harf_(new byte[] { 107, 0 })
                        , new Harf_(new byte[] { 69, 0 }) }), 41);
                    Home_Tab_2_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 97, 0 }), new Harf_(new byte[] { 99, 0 })
                        , new Harf_(new byte[] { 93, 0 }), new Harf_(new byte[] { 113, 0 }), new Harf_(new byte[] { 99, 0 })
                        , new Harf_(new byte[] { 106, 0 }), new Harf_(new byte[] { 93, 0 }), new Harf_(new byte[] { 78, 0 }) }), 41);
                    Home_Tab_3_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 97, 0 }), new Harf_(new byte[] { 118, 0 })
                        , new Harf_(new byte[] { 101, 0 }), new Harf_(new byte[] { 85, 0 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 111, 0 }), new Harf_(new byte[] { 112, 0 }), new Harf_(new byte[] { 106, 0 })
                        , new Harf_(new byte[] { 107, 0 }), new Harf_(new byte[] { 72, 0 }) }), 41);
                    Home_Tab_4_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 111, 0 }), new Harf_(new byte[] { 104, 0 })
                        , new Harf_(new byte[] { 101, 0 }), new Harf_(new byte[] { 93, 0 }), new Harf_(new byte[] { 112, 0 })
                        , new Harf_(new byte[] { 97, 0 }), new Harf_(new byte[] { 70, 0 }) }), 41);
                    Home_Tab_5_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 112, 0 }), new Harf_(new byte[] { 101, 0 })
                        , new Harf_(new byte[] { 116, 0 }), new Harf_(new byte[] { 71, 0 }) }), 41);
                    Home_Tab_0_1_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 104, 0 }), new Harf_(new byte[] { 107, 0 })
                        , new Harf_(new byte[] { 110, 0 }), new Harf_(new byte[] { 112, 0 }), new Harf_(new byte[] { 106, 0 })
                        , new Harf_(new byte[] { 107, 0 }), new Harf_(new byte[] { 69, 0 }) }), 41);
                    Home_Tab_0_2_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 106, 0 }), new Harf_(new byte[] { 93, 0 })
                        , new Harf_(new byte[] { 110, 0 }), new Harf_(new byte[] { 113, 0 }), new Harf_(new byte[] { 83, 0 }) }), 41);
                    Home_Tab_0_3_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 106, 0 }), new Harf_(new byte[] { 107, 0 })
                        , new Harf_(new byte[] { 101, 0 }), new Harf_(new byte[] { 112, 0 }), new Harf_(new byte[] { 93, 0 })
                        , new Harf_(new byte[] { 104, 0 }), new Harf_(new byte[] { 111, 0 }), new Harf_(new byte[] { 106, 0 })
                        , new Harf_(new byte[] { 93, 0 }), new Harf_(new byte[] { 110, 0 }), new Harf_(new byte[] { 86, 0 }) }), 41);
                    Home_Tab_0_4_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 112, 0 }), new Harf_(new byte[] { 106, 0 })
                        , new Harf_(new byte[] { 97, 0 }), new Harf_(new byte[] { 105, 0 }), new Harf_(new byte[] { 105, 0 })
                        , new Harf_(new byte[] { 107, 0 }), new Harf_(new byte[] { 69, 0 }) }), 41);
                    Home_Tab_0_5_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 97, 0 }), new Harf_(new byte[] { 95, 0 })
                        , new Harf_(new byte[] { 101, 0 }), new Harf_(new byte[] { 107, 0 }), new Harf_(new byte[] { 88, 0 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 106, 0 }), new Harf_(new byte[] { 93, 0 })
                        , new Harf_(new byte[] { 110, 0 }), new Harf_(new byte[] { 113, 0 }), new Harf_(new byte[] { 83, 0 }) }), 41);
                    Home_Tab_0_6_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 97, 0 })
                        , new Harf_(new byte[] { 111, 0 }), new Harf_(new byte[] { 101, 0 }), new Harf_(new byte[] { 107, 0 })
                        , new Harf_(new byte[] { 88, 0 }), new Harf_(new byte[] { 112, 0 })
                        , new Harf_(new byte[] { 93, 0 }), new Harf_(new byte[] { 104, 0 }), new Harf_(new byte[] { 111, 0 })
                        ,new Harf_(new byte[] { 106, 0 }), new Harf_(new byte[] { 93, 0 }), new Harf_(new byte[] { 110, 0 })
                        , new Harf_(new byte[] { 86, 0 }) }), 41);
                    Home_Tab_1_Back_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 103, 0 })
                        , new Harf_(new byte[] { 95, 0 }), new Harf_(new byte[] { 93, 0 }), new Harf_(new byte[] { 68, 0 }) }), 41);
                    Home_Tab_1_Name_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 111, 0 })
                        , new Harf_(new byte[] { 97, 0 }), new Harf_(new byte[] { 105, 0 }), new Harf_(new byte[] { 93, 0 })
                        , new Harf_(new byte[] { 80, 0 }) }), 41);
                    Home_Tab_1_Icon_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 111, 0 })
                        , new Harf_(new byte[] { 106, 0 }), new Harf_(new byte[] { 107, 0 }), new Harf_(new byte[] { 95, 0 })
                        , new Harf_(new byte[] { 75, 0 }) }), 41);
                    Home_Tab_1_Txt_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 111, 0 })
                        , new Harf_(new byte[] { 100, 0 }), new Harf_(new byte[] { 95, 0 }), new Harf_(new byte[] { 112, 0 })
                        , new Harf_(new byte[] { 101, 0 }), new Harf_(new byte[] { 115, 0 }), new Harf_(new byte[] { 85, 0 }) }), 41);
                    Home_Tab_1_Txt_Up_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 97, 0 })
                        , new Harf_(new byte[] { 114, 0 }), new Harf_(new byte[] { 101, 0 }), new Harf_(new byte[] { 112, 0 })
                        , new Harf_(new byte[] { 95, 0 }), new Harf_(new byte[] { 67, 0 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 111, 0 }), new Harf_(new byte[] { 100, 0 }), new Harf_(new byte[] { 95, 0 })
                        , new Harf_(new byte[] { 112, 0 }), new Harf_(new byte[] { 101, 0 }), new Harf_(new byte[] { 115, 0 })
                        , new Harf_(new byte[] { 85, 0 }) }), 41);
                    Home_Tab_1_Texts_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 111, 0 })
                        , new Harf_(new byte[] { 112, 0 }), new Harf_(new byte[] { 116, 0 }), new Harf_(new byte[] { 97, 0 })
                        , new Harf_(new byte[] { 86, 0 }) }), 41);
                    Home_Tab_1_Shafafiat_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 117, 0 })
                        , new Harf_(new byte[] { 98, 0 }), new Harf_(new byte[] { 101, 0 }), new Harf_(new byte[] { 95, 0 })
                        , new Harf_(new byte[] { 93, 0 }), new Harf_(new byte[] { 108, 0 }), new Harf_(new byte[] { 81, 0 }) }), 41);
                    Home_Tab_1_Icons_Names[0] = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 96, 0 })
                        , new Harf_(new byte[] { 97, 0 }), new Harf_(new byte[] { 116, 0 }), new Harf_(new byte[] { 101, 0 })
                        , new Harf_(new byte[] { 72, 0 }) }), 41);
                    Home_Tab_1_Icons_Names[1] = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 95, 0 })
                        , new Harf_(new byte[] { 101, 0 }), new Harf_(new byte[] { 105, 0 }), new Harf_(new byte[] { 93, 0 })
                        , new Harf_(new byte[] { 106, 0 }), new Harf_(new byte[] { 117, 0 }), new Harf_(new byte[] { 70, 0 }) }), 41);
                    Home_Tab_3_Font_1 = S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {97,0 }) ,new Harf_(new byte[] {111,0 }) 
                        ,new Harf_(new byte[] {110,0 }) ,new Harf_(new byte[] {97,0 }) ,new Harf_(new byte[] {88,0 }) }), 41);
                    Home_Tab_3_Font_2 = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 3, 0 }), new Harf_(new byte[] { 3, 0 })
                        , new Harf_(new byte[] { 3, 0 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 96, 0 })
                        , new Harf_(new byte[] { 106, 0 }), new Harf_(new byte[] { 93, 0 }), new Harf_(new byte[] { 0, 0 })
                        ,new Harf_(new byte[] { 112, 0 }), new Harf_(new byte[] { 93, 0 }), new Harf_(new byte[] { 104, 0 })
                        , new Harf_(new byte[] { 111, 0 }), new Harf_(new byte[] { 106, 0 }), new Harf_(new byte[] { 93, 0 })
                        , new Harf_(new byte[] { 110, 0 }), new Harf_(new byte[] { 86, 0 }) }), 41);
                }
                Home.Home.Home_Set_Names(Home_Tab_0_Name, Home_Tab_1_Name, Home_Tab_2_Name, Home_Tab_3_Name, Home_Tab_4_Name, Home_Tab_5_Name
                    , Home_Tab_1_Icons_Names
                    , Home_Tab_0_1_Name, Home_Tab_0_2_Name, Home_Tab_0_3_Name, Home_Tab_0_4_Name, Home_Tab_0_5_Name, Home_Tab_0_6_Name
                    , Home_Tab_1_Back_Name, Home_Tab_1_Name_Name, Home_Tab_1_Icon_Name, Home_Tab_1_Txt_Name, Home_Tab_1_Txt_Up_Name
                    , Home_Tab_1_Texts_Name, Home_Tab_1_Shafafiat_Name, Home_Tab_3_Font_1, Home_Tab_3_Font_2);
                Juzh.Control_Set_Name(); Surhe.Control_Set_Name(); Nzul.No_Control_Set_Name(); Ayhe.Control_Set_Name(); Ayhe_Tx.Txt_WE_Set_Name();
                Player_Quran_Panel.Panel_Player_Set_Name(); Player_Tarjumhe_Panel.Panel_Player_Set_Name(); Tarjumhe.Txt_NS_Set_Name();
                Tafsir.Txt_NS_Set_Name();
                Player_Quran_Panel.Panel_Player_Sent_Event_Fil_Name(); Player_Tarjumhe_Panel.Panel_Player_Sent_Event_Fil_Name();
            }
            void Juzh_Controls_Set_Name(My_Page Name_Box, bool Heg)
            {
                if (Language_n.i == 0)
                {
                }
                else if (Language_n.i == 1)
                {
                    Juzh_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 17, 2 }), new Harf_(new byte[] { 45, 1 })
                        , new Harf_(new byte[] { 25, 0 }), new Harf_(new byte[] { 7, 0 }) }), (byte)Name_Box.Height);
                }
                else if (Language_n.i == 2)
                {
                    Juzh_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 17, 2 }), new Harf_(new byte[] { 25, 1 })
                        , new Harf_(new byte[] { 7, 0 }) }), (byte)Name_Box.Height);
                }
                else
                {
                    Juzh_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 118, 0 }), new Harf_(new byte[] { 113, 0 })
                        , new Harf_(new byte[] { 76, 0 }) }), (byte)Name_Box.Height);
                }
                Name_Box.Image = Juzh_Name;
            }
            void Surhe_Controls_Set_Name(My_Page Name_Box, bool Heg)
            {
                if (Language_n.i == 0)
                {
                }
                else if (Language_n.i == 1)
                {
                    Surhe_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 27, 2 }), new Harf_(new byte[] { 45, 1 })
                        , new Harf_(new byte[] { 23, 0 }), new Harf_(new byte[] { 44, 0 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 15, 0 }) }), (byte)Name_Box.Height);
                }
                else if (Language_n.i == 2)
                {
                    Surhe_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 27, 2 }), new Harf_(new byte[] { 45, 1 })
                        , new Harf_(new byte[] { 23, 0 }), new Harf_(new byte[] { 44, 0 }) }), (byte)Name_Box.Height);
                }
                else
                {
                    Surhe_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 93, 0 }), new Harf_(new byte[] { 110, 0 })
                        , new Harf_(new byte[] { 113, 0 }), new Harf_(new byte[] { 85, 0 }) }), (byte)Name_Box.Height);
                }
                Name_Box.Image = Surhe_Name;
            }
            void Nzul_Controls_Set_Name(My_Page Name_Box, bool Heg)
            {
                if (Language_n.i == 0)
                {
                }
                else if (Language_n.i == 1)
                {
                    Nzul_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 21, 0 }), new Harf_(new byte[] { 8, 0 })
                        , new Harf_(new byte[] { 12, 2 }), new Harf_(new byte[] { 44, 1 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 25, 0 }), new Harf_(new byte[] { 8, 0 }), new Harf_(new byte[] { 43, 0 }) })
                        , (byte)Name_Box.Height);
                }
                else if (Language_n.i == 2)
                {
                    Nzul_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 25, 1 })
                        , new Harf_(new byte[] { 45, 0 }), new Harf_(new byte[] { 40, 0 }) }), (byte)Name_Box.Height);
                }
                else
                {
                    Nzul_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 96, 0 }), new Harf_(new byte[] { 93, 0 })
                        , new Harf_(new byte[] { 107, 0 }), new Harf_(new byte[] { 104, 0 }), new Harf_(new byte[] { 106, 0 })
                        , new Harf_(new byte[] { 115, 0 }), new Harf_(new byte[] { 107, 0 }), new Harf_(new byte[] { 70, 0 }) })
                        , (byte)Name_Box.Height);
                }
                Name_Box.Image = Nzul_Name;
            }
            void Ayhe_Controls_Set_Name(My_Page Name_Box, bool Heg)
            {
                if (Language_n.i == 0)
                {
                }
                else if (Language_n.i == 1)
                {
                    Ayhe_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 50, 2 }), new Harf_(new byte[] { 8, 1 })
                        , new Harf_(new byte[] { 48, 2 }), new Harf_(new byte[] { 44, 1 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 15, 0 }) }), (byte)Name_Box.Height);
                }
                else if (Language_n.i == 2)
                {
                    Ayhe_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 11, 0 }), new Harf_(new byte[] { 48, 2 })
                        , new Harf_(new byte[] { 44, 1 }) }), (byte)Name_Box.Height);
                }
                else
                {
                    Ayhe_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 97, 0 }), new Harf_(new byte[] { 111, 0 })
                        , new Harf_(new byte[] { 110, 0 }), new Harf_(new byte[] { 97, 0 }), new Harf_(new byte[] { 88, 0 }) })
                        , (byte)Name_Box.Height);
                }
                Name_Box.Image = Ayhe_Name;
            }
            void Ayhe_Tx_Controls_Set_Name(My_Page Name_Box, bool Heg)
            {
                if (Language_n.i == 0)
                {
                }
                else if (Language_n.i == 1)
                {
                    Ayhe_Tx_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 43, 2 }), new Harf_(new byte[] { 8, 1 })
                        , new Harf_(new byte[] { 45, 0 }), new Harf_(new byte[] { 44, 0 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 23, 0 }), new Harf_(new byte[] { 45, 0 }), new Harf_(new byte[] { 38, 2 })
                        , new Harf_(new byte[] { 48, 1 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 50, 2 })
                        , new Harf_(new byte[] { 8, 1 }), new Harf_(new byte[] { 48, 2 }), new Harf_(new byte[] { 44, 1 })
                        , new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 15, 0 }) }), (byte)Name_Box.Height);
                }
                else if (Language_n.i == 2)
                {
                    Ayhe_Tx_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 42, 2 }), new Harf_(new byte[] { 15, 3 })
                        , new Harf_(new byte[] { 43, 1 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 11, 0 })
                        , new Harf_(new byte[] { 48, 2 }), new Harf_(new byte[] { 44, 1 }) }), (byte)Name_Box.Height);
                }
                else
                {
                    Ayhe_Tx_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 112, 0 }), new Harf_(new byte[] { 116, 0 })
                        , new Harf_(new byte[] { 97, 0 }), new Harf_(new byte[] { 86, 0 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 106, 0 }), new Harf_(new byte[] { 93, 0 }), new Harf_(new byte[] { 110, 0 })
                        , new Harf_(new byte[] { 113, 0 }), new Harf_(new byte[] { 83, 0 }) }), (byte)Name_Box.Height);
                }
                Name_Box.Image = Ayhe_Tx_Name;
            }
            void Tarjumhe_Controls_Set_Name(My_Page Name_Box, bool Heg)
            {
                if (Language_n.i == 0)
                {
                }
                else if (Language_n.i == 1)
                {
                    Tarjumhe_Names = new Bitmap[]
                    {
                        S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {45,0 }) ,new Harf_(new byte[] {0,0 }) 
                            ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {39,2 }) ,new Harf_(new byte[] {49,3 })
                            ,new Harf_(new byte[] {24,1 }) ,new Harf_(new byte[] {8,0 }) ,new Harf_(new byte[] {43,2 })
                            ,new Harf_(new byte[] {48,1 }) ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {38,2 }) 
                            ,new Harf_(new byte[] {45,1 }) ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {21,0 })
                            ,new Harf_(new byte[] {48,0 }) }),(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {45,0 }) ,new Harf_(new byte[] {0,0 })
                            ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {39,2 }) ,new Harf_(new byte[] {49,3 })
                            ,new Harf_(new byte[] {24,1 }) ,new Harf_(new byte[] {8,0 }) ,new Harf_(new byte[] {43,2 })
                            ,new Harf_(new byte[] {48,1 }) ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {35,2 }) 
                            ,new Harf_(new byte[] {8,1 }) ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {27,2 }) 
                            ,new Harf_(new byte[] {48,1 }) }),(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {45,0 }) ,new Harf_(new byte[] {0,0 }) 
                            ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {39,2 }) ,new Harf_(new byte[] {49,3 }) 
                            ,new Harf_(new byte[] {24,1 }) ,new Harf_(new byte[] {8,0 }) ,new Harf_(new byte[] {43,2 }) 
                            ,new Harf_(new byte[] {48,1 }) ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {8,0 }) 
                            ,new Harf_(new byte[] {48,2 }) ,new Harf_(new byte[] {43,3 }) ,new Harf_(new byte[] {39,3 }) 
                            ,new Harf_(new byte[] {40,3 }) ,new Harf_(new byte[] {48,3 }) ,new Harf_(new byte[] {25,1 }) 
                            ,new Harf_(new byte[] {48,0 }) }),(byte)Name_Box.Height)                        
                    };
                }
                else if (Language_n.i == 2)
                {
                    Tarjumhe_Names = new Bitmap[]
                    {
                        S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {15,2 }) ,new Harf_(new byte[] {23,1 })
                            ,new Harf_(new byte[] {17,2 }) ,new Harf_(new byte[] {42,3 }) ,new Harf_(new byte[] {44,1 }) 
                            ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {48,0 }) ,new Harf_(new byte[] {0,0 }) 
                            ,new Harf_(new byte[] {38,2 }) ,new Harf_(new byte[] {23,1 }) ,new Harf_(new byte[] {21,0 })
                            ,new Harf_(new byte[] {48,0 }) }),(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {15,2 }) ,new Harf_(new byte[] {23,1 }) 
                            ,new Harf_(new byte[] {17,2 }) ,new Harf_(new byte[] {42,3 }) ,new Harf_(new byte[] {44,1 })
                            ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {48,0 }) ,new Harf_(new byte[] {0,0 }) 
                            ,new Harf_(new byte[] {35,2 }),new Harf_(new byte[] {8,1 }) ,new Harf_(new byte[] {23,0 })
                            ,new Harf_(new byte[] {27,2 }),new Harf_(new byte[] {48,1 }) }),(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {15,2 }),new Harf_(new byte[] {23,1 }) 
                            ,new Harf_(new byte[] {17,2 }) ,new Harf_(new byte[] {42,3 }) ,new Harf_(new byte[] {44,1 }) 
                            ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {48,0 }) ,new Harf_(new byte[] {0,0 }) 
                            ,new Harf_(new byte[] {8,0 }) ,new Harf_(new byte[] {43,2 }) ,new Harf_(new byte[] {39,3 })
                            ,new Harf_(new byte[] {40,3 }) ,new Harf_(new byte[] {48,3 }) ,new Harf_(new byte[] {27,3 }) 
                            ,new Harf_(new byte[] {48,1 }) }),(byte)Name_Box.Height)                        
                    };
                }
                else
                {
                    Tarjumhe_Names = new Bitmap[]
                    {
                        S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {111,0 }) ,new Harf_(new byte[] {106,0 }) 
                            ,new Harf_(new byte[] {107,0 }) ,new Harf_(new byte[] {101,0 }) ,new Harf_(new byte[] {112,0 }) 
                            ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {104,0 }) ,new Harf_(new byte[] {111,0 }) 
                            ,new Harf_(new byte[] {106,0 }) ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {110,0 }) 
                            ,new Harf_(new byte[] {86,0 }) ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {101,0 }) 
                            ,new Harf_(new byte[] {96,0 }) ,new Harf_(new byte[] {110,0 }) ,new Harf_(new byte[] {113,0 }) 
                            ,new Harf_(new byte[] {77,0 }) })
                            ,(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {111,0 }) ,new Harf_(new byte[] {106,0 })
                            ,new Harf_(new byte[] {107,0 }) ,new Harf_(new byte[] {101,0 }) ,new Harf_(new byte[] {112,0 })
                            ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {104,0 }) ,new Harf_(new byte[] {111,0 })
                            ,new Harf_(new byte[] {106,0 }) ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {110,0 }) 
                            ,new Harf_(new byte[] {86,0 }) ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {106,0 })
                            ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {101,0 }) ,new Harf_(new byte[] {111,0 }) 
                            ,new Harf_(new byte[] {110,0 }) ,new Harf_(new byte[] {97,0 }) ,new Harf_(new byte[] {82,0 }) })
                            ,(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {111,0 }) ,new Harf_(new byte[] {106,0 })
                            ,new Harf_(new byte[] {107,0 }) ,new Harf_(new byte[] {101,0 }) ,new Harf_(new byte[] {112,0 }) 
                            ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {104,0 }) ,new Harf_(new byte[] {111,0 }) 
                            ,new Harf_(new byte[] {106,0 }) ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {110,0 }) 
                            ,new Harf_(new byte[] {86,0 }) ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {100,0 }) 
                            ,new Harf_(new byte[] {111,0 }) ,new Harf_(new byte[] {101,0 }) ,new Harf_(new byte[] {104,0 }) 
                            ,new Harf_(new byte[] {99,0 }) ,new Harf_(new byte[] {106,0 }) ,new Harf_(new byte[] {71,0 }) })
                            ,(byte)Name_Box.Height)
                    };
                }
                Name_Box.Image = Tarjumhe.Txt_NS_Set_Names(Tarjumhe_Names);
            }
            void Tafsir_Controls_Set_Name(My_Page Name_Box, bool Heg)
            {
                if (Language_n.i == 0)
                {
                }
                else if (Language_n.i == 1)
                {
                    Tafsir_Names = new Bitmap[]
                    {
                        S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {15,2 }) ,new Harf_(new byte[] {44,1 })
                            ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {35,2 }) ,new Harf_(new byte[] {27,3 })
                            ,new Harf_(new byte[] {48,3 }) ,new Harf_(new byte[] {23,1 }) ,new Harf_(new byte[] {48,0 })
                            ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {8,0 }) 
                            ,new Harf_(new byte[] {27,2 }) ,new Harf_(new byte[] {48,3 }) ,new Harf_(new byte[] {15,3 })
                            ,new Harf_(new byte[] {43,1 }) }),(byte)Name_Box.Height)
                    };
                }
                else if (Language_n.i == 2)
                {
                    Tafsir_Names = new Bitmap[]
                    {
                        S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {15,2 }) ,new Harf_(new byte[] {35,3 })
                            ,new Harf_(new byte[] {27,3 }) ,new Harf_(new byte[] {48,3 }) ,new Harf_(new byte[] {23,1 }) 
                            ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {8,0 }) 
                            ,new Harf_(new byte[] {27,2 }) ,new Harf_(new byte[] {15,3 }) ,new Harf_(new byte[] {48,3 }) 
                            ,new Harf_(new byte[] {43,1 }) }),(byte)Name_Box.Height)
                    };
                }
                else
                {
                    Tafsir_Names = new Bitmap[]
                    {
                        S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {112,0 }) ,new Harf_(new byte[] {106,0 }) 
                            ,new Harf_(new byte[] {97,0 }) ,new Harf_(new byte[] {105,0 }) ,new Harf_(new byte[] {105,0 }) 
                            ,new Harf_(new byte[] {107,0 }) ,new Harf_(new byte[] {69,0 }) ,new Harf_(new byte[] {0,0 }) 
                            ,new Harf_(new byte[] {106,0 }) ,new Harf_(new byte[] {101,0 }) ,new Harf_(new byte[] {112,0 }) 
                            ,new Harf_(new byte[] {111,0 }) ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {84,0 }) }),(byte)Name_Box.Height)
                    };
                }
                Name_Box.Image = Tafsir.Txt_NS_Set_Names(Tafsir_Names);
            }
            void Player_Quran_Panel_Controls_Set_Name(My_Page Name_Box, bool Heg)
            {
                if (Language_n.i == 0)
                {
                }
                else if (Language_n.i == 1)
                {
                    Player_Quran_Panel_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 21, 0 })
                        , new Harf_(new byte[] { 44, 0 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 43, 2 })
                        , new Harf_(new byte[] { 39, 3 }), new Harf_(new byte[] { 48, 1 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 37, 2 }), new Harf_(new byte[] { 45, 1 }), new Harf_(new byte[] { 23, 0 })
                        , new Harf_(new byte[] { 50, 2 }), new Harf_(new byte[] { 8, 1 }), new Harf_(new byte[] { 43, 0 }) })
                        , (byte)Name_Box.Height);
                }
                else if (Language_n.i == 2)
                {
                    Player_Quran_Panel_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 13, 2 })
                        , new Harf_(new byte[] { 20, 3 }), new Harf_(new byte[] { 28, 1 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 37, 2 }), new Harf_(new byte[] { 23, 1 }), new Harf_(new byte[] { 11, 0 })
                        , new Harf_(new byte[] { 43, 0 }) }), (byte)Name_Box.Height);
                }
                else
                {
                    Player_Quran_Panel_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 97, 0 })
                        , new Harf_(new byte[] { 95, 0 }), new Harf_(new byte[] { 101, 0 }), new Harf_(new byte[] { 107, 0 })
                        , new Harf_(new byte[] { 88, 0 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 106, 0 })
                        , new Harf_(new byte[] { 93, 0 }), new Harf_(new byte[] { 110, 0 }), new Harf_(new byte[] { 113, 0 })
                        , new Harf_(new byte[] { 83, 0 }) }), (byte)Name_Box.Height);
                }
                Name_Box.Image = Player_Quran_Panel_Name;
            }
            void Player_Tarjumhe_Panel_Controls_Set_Name(My_Page Name_Box, bool Heg)
            {
                if (Language_n.i == 0)
                {
                }
                else if (Language_n.i == 1)
                {
                    Player_Tarjumhe_Panel_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 21, 0 })
                        , new Harf_(new byte[] { 44, 0 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 43, 2 })
                        , new Harf_(new byte[] { 39, 3 }), new Harf_(new byte[] { 48, 1 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 45, 0 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 23, 0 })
                        , new Harf_(new byte[] { 39, 2 }), new Harf_(new byte[] { 49, 3 }), new Harf_(new byte[] { 24, 1 })
                        , new Harf_(new byte[] { 8, 0 }), new Harf_(new byte[] { 43, 0 }) }), (byte)Name_Box.Height);
                }
                else if (Language_n.i == 2)
                {
                    Player_Tarjumhe_Panel_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 13, 2 })
                        , new Harf_(new byte[] { 20, 3 }), new Harf_(new byte[] { 28, 1 }), new Harf_(new byte[] { 0, 0 })
                        , new Harf_(new byte[] { 15, 2 }), new Harf_(new byte[] { 23, 1 }), new Harf_(new byte[] { 17, 2 })
                        , new Harf_(new byte[] { 42, 3 }), new Harf_(new byte[] { 44, 1 }) }), (byte)Name_Box.Height);
                }
                else
                {
                    Player_Tarjumhe_Panel_Name = S_Font_Names_Form(new Lin_(new Harf_[] { new Harf_(new byte[] { 97, 0 })
                        , new Harf_(new byte[] { 111, 0 }), new Harf_(new byte[] { 101, 0 }), new Harf_(new byte[] { 107, 0 })
                        , new Harf_(new byte[] { 88, 0 }), new Harf_(new byte[] { 0, 0 }), new Harf_(new byte[] { 111, 0 })
                        , new Harf_(new byte[] { 106, 0 }), new Harf_(new byte[] { 107, 0 }), new Harf_(new byte[] { 101, 0 })
                        , new Harf_(new byte[] { 112, 0 }), new Harf_(new byte[] { 93, 0 }), new Harf_(new byte[] { 104, 0 })
                        , new Harf_(new byte[] { 111, 0 }), new Harf_(new byte[] { 106, 0 }), new Harf_(new byte[] { 93, 0 })
                        , new Harf_(new byte[] { 110, 0 }), new Harf_(new byte[] { 86, 0 }) }), (byte)Name_Box.Height);
                }
                Name_Box.Image = Player_Tarjumhe_Panel_Name;
            }
            void Player_Quran_Panel_Panel_Player_Event_Fil_Nam(My_Page Name_Box, bool Heg)
            {
                if (Language_n.i == 0)
                {
                }
                else if (Language_n.i == 1)
                {
                    Qari_Names = new Bitmap[]
                    {
                          S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {42,2 }) ,new Harf_(new byte[] {8,1 }) 
                              ,new Harf_(new byte[] {44,2 }) ,new Harf_(new byte[] {48,3 }) ,new Harf_(new byte[] {23,1 }) 
                              ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {42,2 }) ,new Harf_(new byte[] {45,1 }) 
                              ,new Harf_(new byte[] {33,2 }) ,new Harf_(new byte[] {48,3 }) ,new Harf_(new byte[] {37,3 }) 
                              ,new Harf_(new byte[] {40,3 }) ,new Harf_(new byte[] {48,1 }) }),(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {27,2 }) ,new Harf_(new byte[] {33,3 }) 
                            ,new Harf_(new byte[] {21,1 }) ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {8,0 }) 
                            ,new Harf_(new byte[] {40,2 }) ,new Harf_(new byte[] {34,3 }) ,new Harf_(new byte[] {8,1 }) 
                            ,new Harf_(new byte[] {42,2 }) ,new Harf_(new byte[] {21,1 }) ,new Harf_(new byte[] {48,0 }) }),(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {42,2 }) ,new Harf_(new byte[] {28,3 })
                            ,new Harf_(new byte[] {8,1 }) ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {48,0 }) 
                            ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {8,0 })                             
                            ,new Harf_(new byte[] {28,2 }) ,new Harf_(new byte[] {21,1 }) ,new Harf_(new byte[] {0,0 })
                            ,new Harf_(new byte[] {33,2 }) ,new Harf_(new byte[] {35,3 }) ,new Harf_(new byte[] {8,1 })
                            ,new Harf_(new byte[] {27,2 }) ,new Harf_(new byte[] {48,1 }) }),(byte)Name_Box.Height)
                    };
                }
                else if (Language_n.i == 2)
                {
                    Qari_Names = new Bitmap[]
                    {
                          S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {42,2 }) ,new Harf_(new byte[] {8,1 })
                              ,new Harf_(new byte[] {44,2 }) ,new Harf_(new byte[] {23,1 }) ,new Harf_(new byte[] {0,0 })
                              ,new Harf_(new byte[] {42,2 }) ,new Harf_(new byte[] {33,3 }) ,new Harf_(new byte[] {48,3 }) 
                              ,new Harf_(new byte[] {37,3 }) ,new Harf_(new byte[] {40,3 }) ,new Harf_(new byte[] {48,1 }) }),(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {27,2 }) ,new Harf_(new byte[] {33,3 }) 
                            ,new Harf_(new byte[] {21,1 }) ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {8,0 }) 
                            ,new Harf_(new byte[] {40,2 }) ,new Harf_(new byte[] {34,3 }) ,new Harf_(new byte[] {8,1 })
                            ,new Harf_(new byte[] {42,2 }),new Harf_(new byte[] {21,1 }) ,new Harf_(new byte[] {48,0 }) }),(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {42,2 }) ,new Harf_(new byte[] {28,3 })
                            ,new Harf_(new byte[] {8,1 }) ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {48,0 }) 
                            ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {8,0 })                             
                            ,new Harf_(new byte[] {28,2 }) ,new Harf_(new byte[] {21,1 }) ,new Harf_(new byte[] {0,0 })
                            ,new Harf_(new byte[] {33,2 }) ,new Harf_(new byte[] {35,3 }) ,new Harf_(new byte[] {8,1 })
                            ,new Harf_(new byte[] {27,2 }) ,new Harf_(new byte[] {48,1 }) }),(byte)Name_Box.Height)
                    };
                }
                else
                {
                    Qari_Names = new Bitmap[]
                    {
                          S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {101,0 }) ,new Harf_(new byte[] {96,0 }) 
                              ,new Harf_(new byte[] {105,0 }) ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {73,0 }) 
                              ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {104,0 }) ,new Harf_(new byte[] {67,0 }) 
                              ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {96,0 }) ,new Harf_(new byte[] {93,0 }) 
                              ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {85,0 }) }),(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {101,0 }) ,new Harf_(new byte[] {104,0 })
                            ,new Harf_(new byte[] {97,0 }) ,new Harf_(new byte[] {109,0 }) ,new Harf_(new byte[] {93,0 })
                            ,new Harf_(new byte[] {107,0 }) ,new Harf_(new byte[] {79,0 }) ,new Harf_(new byte[] {0,0 }) 
                            ,new Harf_(new byte[] {104,0 }) ,new Harf_(new byte[] {67,0 }) ,new Harf_(new byte[] {0,0 }) 
                            ,new Harf_(new byte[] {110,0 }) ,new Harf_(new byte[] {97,0 }) ,new Harf_(new byte[] {100,0 }) 
                            ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {79,0 }) }),(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {101,0 }) ,new Harf_(new byte[] {111,0 }) 
                            ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {98,0 }) ,new Harf_(new byte[] {71,0 }) 
                            ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {104,0 }) ,new Harf_(new byte[] {67,0 }) 
                            ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {101,0 }) ,new Harf_(new byte[] {110,0 })
                            ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {100,0 }) ,new Harf_(new byte[] {111,0 })
                            ,new Harf_(new byte[] {101,0 }) ,new Harf_(new byte[] {79,0 }) }),(byte)Name_Box.Height)
                    };
                }
                Player_Quran_Panel.Panel_Player_Set_Files_Name_S(Qari_Names);
            }
            void Player_Tarjumhe_Panel_Panel_Player_Event_Fil_Nam(My_Page Name_Box, bool Heg)
            {
                if (Language_n.i == 0)
                {
                }
                else if (Language_n.i == 1)
                {
                    Tarjumhe_Names_For_Ply = new Bitmap[]
                    {
                        S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {45,0 }) ,new Harf_(new byte[] {0,0 }) 
                            ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {39,2 }) ,new Harf_(new byte[] {49,3 })
                            ,new Harf_(new byte[] {24,1 }) ,new Harf_(new byte[] {8,0 }) ,new Harf_(new byte[] {43,2 })
                            ,new Harf_(new byte[] {48,1 }) ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {38,2 }) 
                            ,new Harf_(new byte[] {45,1 }) ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {21,0 })
                            ,new Harf_(new byte[] {48,0 }) }),(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {45,0 }) ,new Harf_(new byte[] {0,0 })
                            ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {39,2 }) ,new Harf_(new byte[] {49,3 })
                            ,new Harf_(new byte[] {24,1 }) ,new Harf_(new byte[] {8,0 }) ,new Harf_(new byte[] {43,2 })
                            ,new Harf_(new byte[] {48,1 }) ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {35,2 }) 
                            ,new Harf_(new byte[] {8,1 }) ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {27,2 }) 
                            ,new Harf_(new byte[] {48,1 }) }),(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {45,0 }) ,new Harf_(new byte[] {0,0 }) 
                            ,new Harf_(new byte[] {23,0 }) ,new Harf_(new byte[] {39,2 }) ,new Harf_(new byte[] {49,3 }) 
                            ,new Harf_(new byte[] {24,1 }) ,new Harf_(new byte[] {8,0 }) ,new Harf_(new byte[] {43,2 }) 
                            ,new Harf_(new byte[] {48,1 }) ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {8,0 }) 
                            ,new Harf_(new byte[] {48,2 }) ,new Harf_(new byte[] {43,3 }) ,new Harf_(new byte[] {39,3 }) 
                            ,new Harf_(new byte[] {40,3 }) ,new Harf_(new byte[] {48,3 }) ,new Harf_(new byte[] {25,1 }) 
                            ,new Harf_(new byte[] {48,0 }) }),(byte)Name_Box.Height)                        
                    };
                }
                else if (Language_n.i == 2)
                {
                    Tarjumhe_Names_For_Ply = new Bitmap[]
                    {
                        S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {15,2 }) ,new Harf_(new byte[] {23,1 })
                            ,new Harf_(new byte[] {17,2 }) ,new Harf_(new byte[] {42,3 }) ,new Harf_(new byte[] {44,1 }) 
                            ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {48,0 }) ,new Harf_(new byte[] {0,0 }) 
                            ,new Harf_(new byte[] {38,2 }) ,new Harf_(new byte[] {23,1 }) ,new Harf_(new byte[] {21,0 })
                            ,new Harf_(new byte[] {48,0 }) }),(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {15,2 }) ,new Harf_(new byte[] {23,1 }) 
                            ,new Harf_(new byte[] {17,2 }) ,new Harf_(new byte[] {42,3 }) ,new Harf_(new byte[] {44,1 })
                            ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {48,0 }) ,new Harf_(new byte[] {0,0 }) 
                            ,new Harf_(new byte[] {35,2 }),new Harf_(new byte[] {8,1 }) ,new Harf_(new byte[] {23,0 })
                            ,new Harf_(new byte[] {27,2 }),new Harf_(new byte[] {48,1 }) }),(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {15,2 }),new Harf_(new byte[] {23,1 }) 
                            ,new Harf_(new byte[] {17,2 }) ,new Harf_(new byte[] {42,3 }) ,new Harf_(new byte[] {44,1 }) 
                            ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {48,0 }) ,new Harf_(new byte[] {0,0 }) 
                            ,new Harf_(new byte[] {8,0 }) ,new Harf_(new byte[] {43,2 }) ,new Harf_(new byte[] {39,3 })
                            ,new Harf_(new byte[] {40,3 }) ,new Harf_(new byte[] {48,3 }) ,new Harf_(new byte[] {27,3 }) 
                            ,new Harf_(new byte[] {48,1 }) }),(byte)Name_Box.Height)                        
                    };
                }
                else
                {
                    Tarjumhe_Names_For_Ply = new Bitmap[]
                    {
                        S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {111,0 }) ,new Harf_(new byte[] {106,0 }) 
                            ,new Harf_(new byte[] {107,0 }) ,new Harf_(new byte[] {101,0 }) ,new Harf_(new byte[] {112,0 }) 
                            ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {104,0 }) ,new Harf_(new byte[] {111,0 }) 
                            ,new Harf_(new byte[] {106,0 }) ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {110,0 }) 
                            ,new Harf_(new byte[] {86,0 }) ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {101,0 }) 
                            ,new Harf_(new byte[] {96,0 }) ,new Harf_(new byte[] {110,0 }) ,new Harf_(new byte[] {113,0 }) 
                            ,new Harf_(new byte[] {77,0 }) })
                            ,(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {111,0 }) ,new Harf_(new byte[] {106,0 })
                            ,new Harf_(new byte[] {107,0 }) ,new Harf_(new byte[] {101,0 }) ,new Harf_(new byte[] {112,0 })
                            ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {104,0 }) ,new Harf_(new byte[] {111,0 })
                            ,new Harf_(new byte[] {106,0 }) ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {110,0 }) 
                            ,new Harf_(new byte[] {86,0 }) ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {106,0 })
                            ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {101,0 }) ,new Harf_(new byte[] {111,0 }) 
                            ,new Harf_(new byte[] {110,0 }) ,new Harf_(new byte[] {97,0 }) ,new Harf_(new byte[] {82,0 }) })
                            ,(byte)Name_Box.Height)
                        , S_Font_Names_Form(new Lin_(new Harf_[] {new Harf_(new byte[] {111,0 }) ,new Harf_(new byte[] {106,0 })
                            ,new Harf_(new byte[] {107,0 }) ,new Harf_(new byte[] {101,0 }) ,new Harf_(new byte[] {112,0 }) 
                            ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {104,0 }) ,new Harf_(new byte[] {111,0 }) 
                            ,new Harf_(new byte[] {106,0 }) ,new Harf_(new byte[] {93,0 }) ,new Harf_(new byte[] {110,0 }) 
                            ,new Harf_(new byte[] {86,0 }) ,new Harf_(new byte[] {0,0 }) ,new Harf_(new byte[] {100,0 }) 
                            ,new Harf_(new byte[] {111,0 }) ,new Harf_(new byte[] {101,0 }) ,new Harf_(new byte[] {104,0 }) 
                            ,new Harf_(new byte[] {99,0 }) ,new Harf_(new byte[] {106,0 }) ,new Harf_(new byte[] {71,0 }) })
                            ,(byte)Name_Box.Height)
                    };
                }
                Player_Tarjumhe_Panel.Panel_Player_Set_Files_Name_S(Tarjumhe_Names_For_Ply);
            }
            //-------------------------------------------------------------------// Font Softwer 
            My_Font S_F = new My_Font('S');
            Bitmap S_Font_Names_Form(Lin_ In_put, byte Heg)
            {
                int i, x; x = 0;
                for (i = 0; i < In_put.L.Length; i++)
                {
                    Set_S_Font_Now('H', In_put.L[i].H[0], In_put.L[i].H[1], Heg, false);
                    x += S_F.Horuf[In_put.L[i].H[0]].G_[In_put.L[i].H[1]].H.Hrf_Dit.Wig;
                }
                x += S_F.Horuf[In_put.L[0].H[0]].G_[In_put.L[0].H[1]].H.Hrf_Dit.Heg_By_Hrkt / 4;
                Bitmap I_Font = new Bitmap(x, S_F.Horuf[In_put.L[0].H[0]].G_[In_put.L[0].H[1]].H.Hrf_Dit.Heg);
                S_Font(I_Font, In_put, I_Font.Width - (S_F.Horuf[In_put.L[0].H[0]].G_[In_put.L[0].H[1]].H.Hrf_Dit.Heg_By_Hrkt / 8), 0, false, true);
                return I_Font;
            }
            void S_Font(Bitmap I_Font, Lin_ In_put, int x, int y, bool Hrkt, bool R_To_L)
            {
                Set_S_Font_Now('H', 0, 0, (byte)I_Font.Height, Hrkt); int i, k, x_, y_, T = S_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt / 10;
                Graphics.FromImage(I_Font).Clear(Color.FromArgb(255, 0, 0, 0));
                for (i = 0; i < (In_put.L.Length); i++)
                {
                    Set_S_Font_Now('H', In_put.L[i].H[0], In_put.L[i].H[1], (byte)I_Font.Height, Hrkt);
                    if (R_To_L == true) x = x - S_F.Horuf[In_put.L[i].H[0]].G_[In_put.L[i].H[1]].H.Hrf_Dit.Wig;
                    S_SetHoruf(In_put.L[i].H[0], In_put.L[i].H[1], x - T, y, I_Font);
                    if (In_put.L[i].H.Length > 2)
                    {
                        k = T + T;
                        if (In_put.L[i].H.Length < 4)
                        {
                            Set_S_Font_Now('R', In_put.L[i].H[2], 0, (byte)I_Font.Height, Hrkt);
                            x_ = x + S_F.Horuf[In_put.L[i].H[0]].G_[In_put.L[i].H[1]].H.Hrf_Dit.Hrkt_Point[S_F.Harakat[In_put.L[i].H[2]].H.Hrkt_Dit.b, 0] - T;
                            y_ = S_F.Horuf[In_put.L[i].H[0]].G_[In_put.L[i].H[1]].H.Hrf_Dit.Hrkt_Point[S_F.Harakat[In_put.L[i].H[2]].H.Hrkt_Dit.b, 1];
                            S_SetHarakat(In_put.L[i].H[2], x_, y_, I_Font);
                        }
                        else if (In_put.L[i].H.Length < 5)
                        {
                            Set_S_Font_Now('R', In_put.L[i].H[3], 0, (byte)I_Font.Height, Hrkt);
                            Set_S_Font_Now('R', In_put.L[i].H[2], 0, (byte)I_Font.Height, Hrkt);
                            x_ = x + (S_F.Horuf[In_put.L[i].H[0]].G_[In_put.L[i].H[1]].H.Hrf_Dit.Hrkt_Point[S_F.Harakat[In_put.L[i].H[3]].H.Hrkt_Dit.b, 0] / 2) - T;
                            y_ = S_F.Horuf[In_put.L[i].H[0]].G_[In_put.L[i].H[1]].H.Hrf_Dit.Hrkt_Point[S_F.Harakat[In_put.L[i].H[3]].H.Hrkt_Dit.b, 1];
                            S_SetHarakat(In_put.L[i].H[3], x_, y_, I_Font);
                            x_ = x_ + (S_F.Horuf[In_put.L[i].H[0]].G_[In_put.L[i].H[1]].H.Hrf_Dit.Hrkt_Point[S_F.Harakat[In_put.L[i].H[2]].H.Hrkt_Dit.b, 0]);
                            y_ = S_F.Horuf[In_put.L[i].H[0]].G_[In_put.L[i].H[1]].H.Hrf_Dit.Hrkt_Point[S_F.Harakat[In_put.L[i].H[2]].H.Hrkt_Dit.b, 1];
                            S_SetHarakat(In_put.L[i].H[2], x_, y_, I_Font);
                        }
                        else
                        {
                            Set_S_Font_Now('R', In_put.L[i].H[4], 0, (byte)I_Font.Height, Hrkt);
                            Set_S_Font_Now('R', In_put.L[i].H[3], 0, (byte)I_Font.Height, Hrkt);
                            Set_S_Font_Now('R', In_put.L[i].H[2], 0, (byte)I_Font.Height, Hrkt);
                            x_ = x + (S_F.Horuf[In_put.L[i].H[0]].G_[In_put.L[i].H[1]].H.Hrf_Dit.Hrkt_Point[S_F.Harakat[In_put.L[i].H[4]].H.Hrkt_Dit.b, 0] / 2) - T;
                            y_ = S_F.Horuf[In_put.L[i].H[0]].G_[In_put.L[i].H[1]].H.Hrf_Dit.Hrkt_Point[S_F.Harakat[In_put.L[i].H[4]].H.Hrkt_Dit.b, 1];
                            S_SetHarakat(In_put.L[i].H[4], x_, y_, I_Font);
                            x_ = x_ + (S_F.Horuf[In_put.L[i].H[0]].G_[In_put.L[i].H[1]].H.Hrf_Dit.Hrkt_Point[S_F.Harakat[In_put.L[i].H[3]].H.Hrkt_Dit.b, 0] / 2);
                            y_ = S_F.Horuf[In_put.L[i].H[0]].G_[In_put.L[i].H[1]].H.Hrf_Dit.Hrkt_Point[S_F.Harakat[In_put.L[i].H[3]].H.Hrkt_Dit.b, 1];
                            S_SetHarakat(In_put.L[i].H[3], x_, y_, I_Font);
                            x_ = x_ + (S_F.Horuf[In_put.L[i].H[0]].G_[In_put.L[i].H[1]].H.Hrf_Dit.Hrkt_Point[S_F.Harakat[In_put.L[i].H[2]].H.Hrkt_Dit.b, 0] / 2);
                            y_ = S_F.Horuf[In_put.L[i].H[0]].G_[In_put.L[i].H[1]].H.Hrf_Dit.Hrkt_Point[S_F.Harakat[In_put.L[i].H[2]].H.Hrkt_Dit.b, 1];
                            S_SetHarakat(In_put.L[i].H[2], x_, y_, I_Font);
                        }
                    }
                    if ((i + 1) < (In_put.L.Length) & In_put.L[i].H[1] > 3)
                        if ((In_put.L[i + 1].H[1] == 2 | In_put.L[i + 1].H[1] == 3))
                        { Set_S_Font_Now('L', 0, 0, (byte)I_Font.Height, Hrkt); S_SetS_L(x - 10, y, I_Font); }
                    if (R_To_L == false) x = x + S_F.Horuf[In_put.L[i].H[0]].G_[In_put.L[i].H[1]].H.Hrf_Dit.Wig;
                }
            }
            void S_SetHoruf(int H_i, int H_j, int x, int y, Bitmap I)
            {
                int i;
                for (i = 0; i < S_F.Horuf[H_i].G_[H_j].H.I_L; i++)
                { I.SetPixel(x + S_F.Horuf[H_i].G_[H_j].H.Img[i, 0], y + S_F.Horuf[H_i].G_[H_j].H.Img[i, 1], Color.FromArgb(0, 0, 0, 0)); }
            }
            void S_SetHarakat(int H_i, int x, int y, Bitmap I)
            {
                int i;
                for (i = 0; i < S_F.Harakat[H_i].H.I_L; i++)
                { I.SetPixel(x + S_F.Harakat[H_i].H.Img[i, 0], y + S_F.Harakat[H_i].H.Img[i, 1], Color.FromArgb(0, 0, 0, 0)); }
            }
            void S_SetS_L(int x, int y, Bitmap I)
            {
                int i;
                for (i = 0; i < S_F.L_Img.H.I_L; i++)
                { I.SetPixel(x + S_F.L_Img.H.Img[i, 0], y + S_F.L_Img.H.Img[i, 1], Color.FromArgb(0, 0, 0, 0)); }
            }
            //-------------------------------------------------------------------// Font Quran
            My_Font Q_F = new My_Font('Q');
            void Q_Font(Bitmap Input_Imag, Lin_ Input_Lin, Ayhe_Tx_Objects Tx_Objs)
            {
                Graphics.FromImage(Input_Imag).Clear(Color.Black); int i, k, x, y, x_, y_, T = Quran_Font_Heg / 10;
                x = Tx_Objs.X_; y = Q_F.Horuf[0].G_[0].H.Hrf_Dit.y_T;
                for (i = Tx_Objs.Harf_Timer; (i < Input_Lin.L.Length); i++)
                    if ((x + Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Wig) < Tx_Objs.X_E)
                    {
                        Q_SetHoruf(Input_Imag, Input_Lin.L[i].H[0], Input_Lin.L[i].H[1], x - T, y, -5);
                        k = T + T;
                        if (Input_Lin.L[i].H.Length < 4)
                        {
                            x_ = x + Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                [Q_F.Harakat[Input_Lin.L[i].H[2]].H.Hrkt_Dit.b, 0] - T;
                            y_ = Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                [Q_F.Harakat[Input_Lin.L[i].H[2]].H.Hrkt_Dit.b, 1];
                            Q_SetHarakat(Input_Imag, Input_Lin.L[i].H[2], x_, y_);
                        }
                        else if (Input_Lin.L[i].H.Length < 5)
                        {
                            x_ = x + (Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                [Q_F.Harakat[Input_Lin.L[i].H[3]].H.Hrkt_Dit.b, 0] / 2) - T;
                            y_ = Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                [Q_F.Harakat[Input_Lin.L[i].H[3]].H.Hrkt_Dit.b, 1];
                            Q_SetHarakat(Input_Imag, Input_Lin.L[i].H[3], x_, y_);
                            x_ = x_ + (Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                [Q_F.Harakat[Input_Lin.L[i].H[2]].H.Hrkt_Dit.b, 0]);
                            y_ = Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                [Q_F.Harakat[Input_Lin.L[i].H[2]].H.Hrkt_Dit.b, 1];
                            Q_SetHarakat(Input_Imag, Input_Lin.L[i].H[2], x_, y_);
                        }
                        else
                        {
                            x_ = x + (Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                [Q_F.Harakat[Input_Lin.L[i].H[4]].H.Hrkt_Dit.b, 0] / 2) - T;
                            y_ = Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                [Q_F.Harakat[Input_Lin.L[i].H[4]].H.Hrkt_Dit.b, 1];
                            Q_SetHarakat(Input_Imag, Input_Lin.L[i].H[4], x_, y_);
                            x_ = x_ + (Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                [Q_F.Harakat[Input_Lin.L[i].H[3]].H.Hrkt_Dit.b, 0] / 2);
                            y_ = Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                [Q_F.Harakat[Input_Lin.L[i].H[3]].H.Hrkt_Dit.b, 1];
                            Q_SetHarakat(Input_Imag, Input_Lin.L[i].H[3], x_, y_);
                            x_ = x_ + (Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                [Q_F.Harakat[Input_Lin.L[i].H[2]].H.Hrkt_Dit.b, 0] / 2);
                            y_ = Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                [Q_F.Harakat[Input_Lin.L[i].H[2]].H.Hrkt_Dit.b, 1];
                            Q_SetHarakat(Input_Imag, Input_Lin.L[i].H[2], x_, y_);
                        }
                        x = x + Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Wig;
                        if (Input_Lin.L[i].H[1] > 3 & ((i + 1) < Input_Lin.L.Length))
                            if (Input_Lin.L[i + 1].H[1] == 2 | Input_Lin.L[i + 1].H[1] == 3)
                            {
                                Q_SetQ_L(Input_Imag, x - 10, y);
                            }
                    }
                    else { goto End; }
            End: ;
                if (i < Input_Lin.L.Length)
                {
                    x = Tx_Objs.X_E - x; x = (x * 9) / Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Wig; x = 9 - x;
                    Q_SetHoruf(Input_Imag, Input_Lin.L[i].H[0], Input_Lin.L[i].H[1], Input_Imag.Width
                        - Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Wig
                        - 1 - Tx_Objs.Points[x].X - T, Tx_Objs.Points[x].Y, Tx_Objs.S_H[x]);
                }
                i = Tx_Objs.Harf_Timer; x = Tx_Objs.X_;
                if (i >= 0 & (i < Input_Lin.L.Length))
                {
                    if ((Input_Lin.L[i].H[1] == 2 | Input_Lin.L[i].H[1] == 3) & ((i - 1) >= 0))
                        if (Input_Lin.L[i - 1].H[1] > 3)
                        {
                            Q_SetQ_L(Input_Imag, x - 10, y);
                        }
                }
                i -= 1;
                if (i >= 0) x = x - Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Wig;
                while (i >= 0 & x > Tx_Objs.X_H)
                {
                    Q_SetHoruf(Input_Imag, Input_Lin.L[i].H[0], Input_Lin.L[i].H[1], x - T, y, -5);
                    k = T + T;
                    if (Input_Lin.L[i].H.Length < 4)
                    {
                        x_ = x + Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                            [Q_F.Harakat[Input_Lin.L[i].H[2]].H.Hrkt_Dit.b, 0] - T;
                        y_ = Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                            [Q_F.Harakat[Input_Lin.L[i].H[2]].H.Hrkt_Dit.b, 1];
                        Q_SetHarakat(Input_Imag, Input_Lin.L[i].H[2], x_, y_);
                    }
                    else if (Input_Lin.L[i].H.Length < 5)
                    {
                        x_ = x + (Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                            [Q_F.Harakat[Input_Lin.L[i].H[3]].H.Hrkt_Dit.b, 0] / 2) - T;
                        y_ = Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                            [Q_F.Harakat[Input_Lin.L[i].H[3]].H.Hrkt_Dit.b, 1];
                        Q_SetHarakat(Input_Imag, Input_Lin.L[i].H[3], x_, y_);
                        x_ = x_ + (Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                            [Q_F.Harakat[Input_Lin.L[i].H[2]].H.Hrkt_Dit.b, 0]);
                        y_ = Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                            [Q_F.Harakat[Input_Lin.L[i].H[2]].H.Hrkt_Dit.b, 1];
                        Q_SetHarakat(Input_Imag, Input_Lin.L[i].H[2], x_, y_);
                    }
                    else
                    {
                        x_ = x + (Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                            [Q_F.Harakat[Input_Lin.L[i].H[4]].H.Hrkt_Dit.b, 0] / 2) - T;
                        y_ = Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                            [Q_F.Harakat[Input_Lin.L[i].H[4]].H.Hrkt_Dit.b, 1];
                        Q_SetHarakat(Input_Imag, Input_Lin.L[i].H[4], x_, y_);
                        x_ = x_ + (Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                            [Q_F.Harakat[Input_Lin.L[i].H[3]].H.Hrkt_Dit.b, 0] / 2);
                        y_ = Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                            [Q_F.Harakat[Input_Lin.L[i].H[3]].H.Hrkt_Dit.b, 1];
                        Q_SetHarakat(Input_Imag, Input_Lin.L[i].H[3], x_, y_);
                        x_ = x_ + (Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                            [Q_F.Harakat[Input_Lin.L[i].H[2]].H.Hrkt_Dit.b, 0] / 2);
                        y_ = Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                            [Q_F.Harakat[Input_Lin.L[i].H[2]].H.Hrkt_Dit.b, 1];
                        Q_SetHarakat(Input_Imag, Input_Lin.L[i].H[2], x_, y_);
                    }
                    if ((Input_Lin.L[i].H[1] == 2 | Input_Lin.L[i].H[1] == 3) & ((i - 1) >= 0))
                        if (Input_Lin.L[i - 1].H[1] > 3)
                        {
                            Q_SetQ_L(Input_Imag, x - 10, y);
                        }
                    i = i - 1;
                    if (i >= 0) x = x - Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Wig;
                }
                if (i >= 0)
                {
                    x = Tx_Objs.X_H - x; x = (x * 9) / Q_F.Horuf[Input_Lin.L[i].H[0]].G_[Input_Lin.L[i].H[1]].H.Hrf_Dit.Wig;
                    Q_SetHoruf(Input_Imag, Input_Lin.L[i].H[0], Input_Lin.L[i].H[1], Tx_Objs.Points[x].X - T, Tx_Objs.Points[x].Y, Tx_Objs.S_H[x]);
                }
            }
            void Q_SetHoruf(Bitmap I, int H_i, int H_j, int x, int y, double Alfa)
            {
                int i, A;
                if (Alfa < 0)
                    for (i = 0; i < Q_F.Horuf[H_i].G_[H_j].H.I_L; i++)
                    {
                        A = I.GetPixel(x + Q_F.Horuf[H_i].G_[H_j].H.Img[i, 0], y + Q_F.Horuf[H_i].G_[H_j].H.Img[i, 1]).A
                        - Q_F.Horuf[H_i].G_[H_j].H.Img[i, 2]; if (A < 0) A = 0;
                        I.SetPixel(x + Q_F.Horuf[H_i].G_[H_j].H.Img[i, 0], y + Q_F.Horuf[H_i].G_[H_j].H.Img[i, 1], Color.FromArgb(A, 0, 0, 0));
                    }
                else
                {
                    for (i = 0; i < Q_F.Horuf[H_i].G_[H_j].H.I_L; i++)
                    {
                        A = (int)(y + Q_F.Horuf[H_i].G_[H_j].H.Img[i, 1] * Alfa);
                        if (A >= 0 & A < I.Height)
                            I.SetPixel((int)(x + Q_F.Horuf[H_i].G_[H_j].H.Img[i, 0] * Alfa),
                                 A, Color.FromArgb((255 - Q_F.Horuf[H_i].G_[H_j].H.Img[i, 2]), 0, 0, 0));
                    }
                }
            }
            void Q_SetHarakat(Bitmap I, int H_i, int x, int y)
            {
                int i, A;
                for (i = 0; i < Q_F.Harakat[H_i].H.I_L; i++)
                {
                    A = I.GetPixel(x + Q_F.Harakat[H_i].H.Img[i, 0], y + Q_F.Harakat[H_i].H.Img[i, 1]).A - Q_F.Harakat[H_i].H.Img[i, 2];
                    if (A < 0) A = 0; I.SetPixel(x + Q_F.Harakat[H_i].H.Img[i, 0], y + Q_F.Harakat[H_i].H.Img[i, 1], Color.FromArgb(A, 0, 0, 0));
                }
            }
            void Q_SetQ_L(Bitmap I, int x, int y)
            {
                int i, A;
                for (i = 0; i < Q_F.L_Img.H.I_L; i++)
                {
                    A = I.GetPixel(x + Q_F.L_Img.H.Img[i, 0], y + Q_F.L_Img.H.Img[i, 1]).A - Q_F.L_Img.H.Img[i, 2];
                    if (A < 0) A = 0; I.SetPixel(x + Q_F.L_Img.H.Img[i, 0], y + Q_F.L_Img.H.Img[i, 1], Color.FromArgb(A, 0, 0, 0));
                }
            }
            //-------------------------------------------------------------------// Font Servis
            void Servis_Font(Bitmap Input_Imag, Text_ Input_Lins, Servis_Objects Tx_Objs)
            {
                Graphics.FromImage(Input_Imag).Clear(Color.Black);
                int n, i, k, x, y, H, T = Servis_Font_Heg / 10; y = Tx_Objs.Y_; n = Tx_Objs.Lin_Timer;
                H = (Input_Lins.Hrkt == true) ? T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt :
                    (T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg + ((T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt - T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg) / 2));
                x = -(H / 5); while (y > x & (n > 0)) { y -= H; n -= 1; }
                y += ((T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg_By_Hrkt - T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg) / 4);
                while (y < (Input_Imag.Height - (H / 5)) & n < Input_Lins.L_S.Length)
                {
                    x = (Input_Lins.Lft_to_Rit == true) ? (Servis_Font_Heg / 4) : (Input_Imag.Width - (Servis_Font_Heg / 4) - 1);
                    for (i = 0; i < Input_Lins.L_S[n].L.Length; i++)
                    {
                        if (Input_Lins.Lft_to_Rit == false)
                        {
                            if (Input_Lins.L_S[n].L[i].H[1] > 3 & ((i - 1) >= 0))
                                if (Input_Lins.L_S[n].L[i - 1].H[1] == 2 | Input_Lins.L_S[n].L[i - 1].H[1] == 3) { T_SetT_L(Input_Imag, x - 10, y); }
                            x = x - T_F.Horuf[Input_Lins.L_S[n].L[i].H[0]].G_[Input_Lins.L_S[n].L[i].H[1]].H.Hrf_Dit.Wig;
                        }
                        T_SetHoruf(Input_Imag, Input_Lins.L_S[n].L[i].H[0], Input_Lins.L_S[n].L[i].H[1], x - T, y);
                        k = T + T;
                        if (Input_Lins.L_S[n].L[i].H.Length > 2)
                        {
                            int x_, y_;
                            if (Input_Lins.L_S[n].L[i].H.Length < 4)
                            {
                                x_ = x + T_F.Horuf[Input_Lins.L_S[n].L[i].H[0]].G_[Input_Lins.L_S[n].L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                    [T_F.Harakat[Input_Lins.L_S[n].L[i].H[2]].H.Hrkt_Dit.b, 0] - T;
                                y_ = y - T_F.Horuf[0].G_[0].H.Hrf_Dit.y_T
                                    + T_F.Horuf[Input_Lins.L_S[n].L[i].H[0]].G_[Input_Lins.L_S[n].L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                    [T_F.Harakat[Input_Lins.L_S[n].L[i].H[2]].H.Hrkt_Dit.b, 1];
                                T_SetHarakat(Input_Imag, Input_Lins.L_S[n].L[i].H[2], x_, y_);
                            }
                            else if (Input_Lins.L_S[n].L[i].H.Length < 5)
                            {
                                x_ = x + (T_F.Horuf[Input_Lins.L_S[n].L[i].H[0]].G_[Input_Lins.L_S[n].L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                    [T_F.Harakat[Input_Lins.L_S[n].L[i].H[3]].H.Hrkt_Dit.b, 0] / 2) - T;
                                y_ = y - T_F.Horuf[0].G_[0].H.Hrf_Dit.y_T
                                    + T_F.Horuf[Input_Lins.L_S[n].L[i].H[0]].G_[Input_Lins.L_S[n].L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                    [T_F.Harakat[Input_Lins.L_S[n].L[i].H[3]].H.Hrkt_Dit.b, 1];
                                T_SetHarakat(Input_Imag, Input_Lins.L_S[n].L[i].H[3], x_, y_);
                                x_ = x_ + (T_F.Horuf[Input_Lins.L_S[n].L[i].H[0]].G_[Input_Lins.L_S[n].L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                    [T_F.Harakat[Input_Lins.L_S[n].L[i].H[2]].H.Hrkt_Dit.b, 0]);
                                y_ = y - T_F.Horuf[0].G_[0].H.Hrf_Dit.y_T
                                    + T_F.Horuf[Input_Lins.L_S[n].L[i].H[0]].G_[Input_Lins.L_S[n].L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                    [T_F.Harakat[Input_Lins.L_S[n].L[i].H[2]].H.Hrkt_Dit.b, 1];
                                T_SetHarakat(Input_Imag, Input_Lins.L_S[n].L[i].H[2], x_, y_);
                            }
                            else
                            {
                                x_ = x + (T_F.Horuf[Input_Lins.L_S[n].L[i].H[0]].G_[Input_Lins.L_S[n].L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                    [T_F.Harakat[Input_Lins.L_S[n].L[i].H[4]].H.Hrkt_Dit.b, 0] / 2) - T;
                                y_ = y - T_F.Horuf[0].G_[0].H.Hrf_Dit.y_T
                                    + T_F.Horuf[Input_Lins.L_S[n].L[i].H[0]].G_[Input_Lins.L_S[n].L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                    [T_F.Harakat[Input_Lins.L_S[n].L[i].H[4]].H.Hrkt_Dit.b, 1];
                                T_SetHarakat(Input_Imag, Input_Lins.L_S[n].L[i].H[4], x_, y_);
                                x_ = x_ + (T_F.Horuf[Input_Lins.L_S[n].L[i].H[0]].G_[Input_Lins.L_S[n].L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                    [T_F.Harakat[Input_Lins.L_S[n].L[i].H[3]].H.Hrkt_Dit.b, 0] / 2);
                                y_ = y - T_F.Horuf[0].G_[0].H.Hrf_Dit.y_T
                                    + T_F.Horuf[Input_Lins.L_S[n].L[i].H[0]].G_[Input_Lins.L_S[n].L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                    [T_F.Harakat[Input_Lins.L_S[n].L[i].H[3]].H.Hrkt_Dit.b, 1];
                                T_SetHarakat(Input_Imag, Input_Lins.L_S[n].L[i].H[3], x_, y_);
                                x_ = x_ + (T_F.Horuf[Input_Lins.L_S[n].L[i].H[0]].G_[Input_Lins.L_S[n].L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                    [T_F.Harakat[Input_Lins.L_S[n].L[i].H[2]].H.Hrkt_Dit.b, 0] / 2);
                                y_ = y - T_F.Horuf[0].G_[0].H.Hrf_Dit.y_T
                                    + T_F.Horuf[Input_Lins.L_S[n].L[i].H[0]].G_[Input_Lins.L_S[n].L[i].H[1]].H.Hrf_Dit.Hrkt_Point
                                    [T_F.Harakat[Input_Lins.L_S[n].L[i].H[2]].H.Hrkt_Dit.b, 1];
                                T_SetHarakat(Input_Imag, Input_Lins.L_S[n].L[i].H[2], x_, y_);
                            }
                        }
                        if (Input_Lins.Lft_to_Rit == true)
                        {
                            x = x + T_F.Horuf[Input_Lins.L_S[n].L[i].H[0]].G_[Input_Lins.L_S[n].L[i].H[1]].H.Hrf_Dit.Wig;
                            if (Input_Lins.L_S[n].L[i].H[1] > 3 & ((i + 1) < Input_Lins.L_S[n].L.Length))
                                if (Input_Lins.L_S[n].L[i + 1].H[1] == 2 | Input_Lins.L_S[n].L[i + 1].H[1] == 3)
                                {
                                    T_SetT_L(Input_Imag, x - 10, y);
                                }
                        }
                    }
                    y += H; n += 1;
                }
            }
            void T_SetHoruf(Bitmap I, int H_i, int H_j, int x, int y)
            {
                int i, A;
                if (y >= 0 & (y + T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg) < I.Height)
                {
                    for (i = 0; i < T_F.Horuf[H_i].G_[H_j].H.I_L; i++)
                    {
                        A = I.GetPixel(x + T_F.Horuf[H_i].G_[H_j].H.Img[i, 0], y + T_F.Horuf[H_i].G_[H_j].H.Img[i, 1]).A
                        - T_F.Horuf[H_i].G_[H_j].H.Img[i, 2]; if (A < 0) A = 0;
                        I.SetPixel(x + T_F.Horuf[H_i].G_[H_j].H.Img[i, 0], y + T_F.Horuf[H_i].G_[H_j].H.Img[i, 1], Color.FromArgb(A, 0, 0, 0));
                    }
                }
                else
                {
                    int y_;
                    for (i = 0; i < T_F.Horuf[H_i].G_[H_j].H.I_L; i++)
                    {
                        y_ = y + T_F.Horuf[H_i].G_[H_j].H.Img[i, 1];
                        if (y_ >= 0 & y_ < I.Height)
                        {
                            A = I.GetPixel(x + T_F.Horuf[H_i].G_[H_j].H.Img[i, 0], y_).A
                            - T_F.Horuf[H_i].G_[H_j].H.Img[i, 2]; if (A < 0) A = 0;
                            I.SetPixel(x + T_F.Horuf[H_i].G_[H_j].H.Img[i, 0], y_, Color.FromArgb(A, 0, 0, 0));
                        }
                    }
                }
            }
            void T_SetHarakat(Bitmap I, int H_i, int x, int y)
            {
                int i, A;
                if (y >= 0 & (y + T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg) < I.Height)
                {
                    for (i = 0; i < T_F.Harakat[H_i].H.I_L; i++)
                    {
                        A = I.GetPixel(x + T_F.Harakat[H_i].H.Img[i, 0], y + T_F.Harakat[H_i].H.Img[i, 1]).A - T_F.Harakat[H_i].H.Img[i, 2];
                        if (A < 0) A = 0; I.SetPixel(x + T_F.Harakat[H_i].H.Img[i, 0], y + T_F.Harakat[H_i].H.Img[i, 1], Color.FromArgb(A, 0, 0, 0));
                    }
                }
                else
                {
                    int y_;
                    for (i = 0; i < T_F.Harakat[H_i].H.I_L; i++)
                    {
                        y_ = y + T_F.Harakat[H_i].H.Img[i, 1];
                        if (y_ >= 0 & y_ < I.Height)
                        {
                            A = I.GetPixel(x + T_F.Harakat[H_i].H.Img[i, 0], y_).A - T_F.Harakat[H_i].H.Img[i, 2];
                            if (A < 0) A = 0; I.SetPixel(x + T_F.Harakat[H_i].H.Img[i, 0], y_, Color.FromArgb(A, 0, 0, 0));
                        }
                    }
                }
            }
            void T_SetT_L(Bitmap I, int x, int y)
            {
                int i, A;
                if (y >= 0 & (y + T_F.Horuf[0].G_[0].H.Hrf_Dit.Heg) < I.Height)
                {
                    for (i = 0; i < T_F.L_Img.H.I_L; i++)
                    {
                        A = I.GetPixel(x + T_F.L_Img.H.Img[i, 0], y + T_F.L_Img.H.Img[i, 1]).A - T_F.L_Img.H.Img[i, 2];
                        if (A < 0) A = 0; I.SetPixel(x + T_F.L_Img.H.Img[i, 0], y + T_F.L_Img.H.Img[i, 1], Color.FromArgb(A, 0, 0, 0));
                    }
                }
                else
                {
                    int y_;
                    for (i = 0; i < T_F.L_Img.H.I_L; i++)
                    {
                        y_ = y + T_F.L_Img.H.Img[i, 1];
                        if (y_ >= 0 & y_ < I.Height)
                        {
                            A = I.GetPixel(x + T_F.L_Img.H.Img[i, 0], y_).A - T_F.L_Img.H.Img[i, 2];
                            if (A < 0) A = 0; I.SetPixel(x + T_F.L_Img.H.Img[i, 0], y_, Color.FromArgb(A, 0, 0, 0));
                        }
                    }
                }
            }
            //-------------------------------------------------------------------// GetData_Of_Numbers
            Lin_ GetData_Of_Numbers(int i)
            {
                if (i < 10)
                {
                    return new Lin_(new Harf_[] { new Harf_(new byte[] { Horuf_Bhe_Number(i.ToString()), 0 }) });
                }
                else if (i < 100)
                {
                    byte a; a = (byte)(i % 10); i = i / 10;
                    return new Lin_(new Harf_[] { new Harf_(new byte[] { Horuf_Bhe_Number(i.ToString()), 0 })
                        , new Harf_(new byte[] { Horuf_Bhe_Number(a.ToString()), 0 }) });
                }
                else
                {
                    byte a, b; b = (byte)(i % 10); i = i / 10; a = (byte)(i % 10); i = i / 10;
                    return new Lin_(new Harf_[] { new Harf_(new byte[] { Horuf_Bhe_Number(i.ToString()), 0 })
                        , new Harf_(new byte[] { Horuf_Bhe_Number(a.ToString()), 0 }) 
                        , new Harf_(new byte[] { Horuf_Bhe_Number(b.ToString()), 0 }) });
                }
            }
            int Width_Image_For_Lin_In_Softwer_Font(Lin_ L, byte Heg, bool Hrkt)
            {
                int W = 0, i;
                for (i = 0; i < L.L.Length; i++)
                { Set_S_Font_Now('H', L.L[i].H[0], L.L[i].H[1], Heg, Hrkt); W = W + S_F.Horuf[L.L[i].H[0]].G_[L.L[i].H[1]].H.Hrf_Dit.Wig; }
                return W;
            }
            //-------------------------------------------------------------------// Quran GetData
            public Quran Quran_ = new Quran();
            Lin_ Quran_GetData(int Surhe, int Ayhe)
            {
                Quran.A Q = Quran_.GetData(Surhe, Ayhe); int i, j, l = 0, t = 0; Harf_[] T_; Lin_ D = new Lin_(new Harf_[Q.L[0]]); t = 0;
                for (i = 0; i < Q.L[0]; i++)
                    if (Q.Ayhe[i, 0] == 41 | Q.Ayhe[i, 0] == 40 & (i + 1) < Q.L[0])
                    {
                        if (Q.Ayhe[i + 1, 0] == 8)
                        {
                            D.L[D.L.Length - 1 - i] = new Harf_(new byte[] { Q.Ayhe[i, 0], 6, Q.Ayhe[i, 1], Q.Ayhe[i + 1, 1] });
                            i = i + 1; t = t + 1;
                        }
                        else if (Q.Ayhe[i + 1, 0] == 9)
                        {
                            D.L[D.L.Length - 1 - i] = new Harf_(new byte[] { Q.Ayhe[i, 0], 5, Q.Ayhe[i, 1], Q.Ayhe[i + 1, 1] });
                            i = i + 1; t = t + 1;
                        }
                        else if (Q.Ayhe[i + 1, 0] == 10)
                        {
                            D.L[D.L.Length - 1 - i] = new Harf_(new byte[] { Q.Ayhe[i, 0], 4, Q.Ayhe[i, 1], Q.Ayhe[i + 1, 1] });
                            i = i + 1; t = t + 1;
                        }
                        else if (Q.Ayhe[i + 1, 0] == 11)
                        {
                            D.L[D.L.Length - 1 - i] = new Harf_(new byte[] { Q.Ayhe[i, 0], 7, Q.Ayhe[i, 1], Q.Ayhe[i + 1, 1] });
                            i = i + 1; t = t + 1;
                        }
                        else if (Q.Ayhe[i + 1, 0] == 7 & (i + 2) < Q.L[0])
                        {
                            if (Q.Ayhe[i + 2, 0] == 8 | Q.Ayhe[i + 2, 0] == 9 | Q.Ayhe[i + 2, 0] == 10)
                            {
                                D.L[D.L.Length - 1 - i] = new Harf_(new byte[] { Q.Ayhe[i, 0], 7, Q.Ayhe[i, 1]
                                            , Q.Ayhe[i + 1, 1], Q.Ayhe[i + 2, 1] });
                                i = i + 2; t = t + 2;
                            }
                            else
                            {
                                j = 0; if (i > 0 & S_F.Horuf[Q.Ayhe[i, 0]].G_.Length > 1) if (S_F.Horuf[Q.Ayhe[(i - 1), 0]].G_.Length > 2) j = 1;
                                if (S_F.Horuf[Q.Ayhe[i, 0]].G_.Length > 2 & i < (Q.L[0] - 1)) if (S_F.Horuf[Q.Ayhe[(i + 1), 0]].G_.Length > 1) j = j + 2;
                                D.L[D.L.Length - 1 - i] = new Harf_(new byte[] { Q.Ayhe[i, 0], (byte)j, Q.Ayhe[i, 1] });
                            }
                        }
                        else
                        {
                            j = 0; if (i > 0 & S_F.Horuf[Q.Ayhe[i, 0]].G_.Length > 1) if (S_F.Horuf[Q.Ayhe[(i - 1), 0]].G_.Length > 2) j = 1;
                            if (S_F.Horuf[Q.Ayhe[i, 0]].G_.Length > 2 & i < (Q.L[0] - 1)) if (S_F.Horuf[Q.Ayhe[(i + 1), 0]].G_.Length > 1) j = j + 2;
                            D.L[D.L.Length - 1 - i] = new Harf_(new byte[] { Q.Ayhe[i, 0], (byte)j, Q.Ayhe[i, 1] });
                        }
                    }
                    else
                    {
                        j = 0; if (i > 0 & S_F.Horuf[Q.Ayhe[i, 0]].G_.Length > 1) if (S_F.Horuf[Q.Ayhe[(i - 1), 0]].G_.Length > 2) j = 1;
                        if (S_F.Horuf[Q.Ayhe[i, 0]].G_.Length > 2 & i < (Q.L[0] - 1)) if (S_F.Horuf[Q.Ayhe[(i + 1), 0]].G_.Length > 1) j = j + 2;
                        D.L[D.L.Length - 1 - i] = new Harf_(new byte[] { Q.Ayhe[i, 0], (byte)j, Q.Ayhe[i, 1] });
                    }
                if (t > 0)
                {
                    T_ = new Harf_[D.L.Length - t];
                    j = 0; for (i = 0; i < D.L.Length; i++) if (D.L[i] != null) { T_[j] = D.L[i]; j = j + 1; }
                    D.L = T_;
                }
                return D;
            }
            //-------------------------------------------------------------------// Servis GetData
            My_Font T_F = new My_Font('T');
            Text_ FileTxt_GetData(int Surhe__, int Ayhe__, int Wight__, string Fil_Name)
            {
                string s; int i, j, l, t = 0; byte[] Q = null, Q_H = null; Text_ Txt_ = new Text_();
                if (Ayhe__ == 0) if (Surhe__ == 1 | Surhe__ == 9) { Surhe__ = 0; Ayhe__ = 1; } else { Surhe__ = 0; Ayhe__ = 2; }
                if (File.Exists((Roor_Url + Fil_Name + @"\Harf[" + Surhe__.ToString() + "][" + Ayhe__.ToString() + "]")) == true)
                {
                    using (StreamReader H = File.OpenText(Roor_Url + Fil_Name + @"\Harf[" + Surhe__.ToString() + "][" + Ayhe__.ToString() + "]"))
                    {
                        s = H.ReadLine();
                        if (s == "###")
                        {
                            Text_ Txt = new Text_(); Txt.Hrkt = false; Txt.Lft_to_Rit = true;
                            Txt.L_S = new Lin_[] { new Lin_(new Harf_[] { new Harf_(new byte[] { 0, 0 }) }) };
                            return Txt;
                        }
                        else { Q = new byte[int.Parse(s)]; }
                        if (File.Exists((Roor_Url + Fil_Name + @"\Harf_G[" + Surhe__.ToString() + "][" + Ayhe__.ToString() + "]")) == true)
                        {
                            using (StreamReader H_ = File.OpenText(Roor_Url + Fil_Name + @"\Harf_G[" + Surhe__.ToString() + "][" + Ayhe__.ToString() + "]"))
                            {
                                Q_H = new byte[int.Parse(H_.ReadLine())]; i = 0; s = H.ReadLine();
                                while (s != "#")
                                {
                                    Q[i] = byte.Parse(s);
                                    Q_H[i] = byte.Parse(H_.ReadLine());
                                    s = H.ReadLine();
                                    i = i + 1;
                                }
                            }
                        }
                    }
                    Txt_.Lft_to_Rit = (Tarjumhe_n.i < 2) ? false : true;
                }
                if (Q == null)
                {
                    if (Language_n.i == 0)
                    {
                        Q = new byte[] 
                        {
                            86,100,97,0,111,107,98,112,115,97,110,0,101,111,0,96,93,105,93,99,97,0,2,82,104,97,93,111,97,0,101,106,111,112,93,104,104,0,106,107,115,3
                        };
                        Q_H = new byte[] 
                        {
                            0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0
                        };
                        Txt_.Lft_to_Rit = true;
                    }
                    else if (Language_n.i == 1)
                    {
                        Q = new byte[] 
                        {
                            35,8,48,48,0,40,44,0,38,8,43,0,20,23,8,13,0,12,45,43,0,15,38,8,48,44,0,21,45,12,8,23,44,0,43,44,0,23,42,0,8,35,25,8
                            ,23,44,0,38,44,0,48,0,43,29,12,0,38,44,0,43,44,0,45,44,3
                        };
                        Q_H = new byte[] 
                        {
                            2,1,2,1,0,2,1,0,2,1,0,0,2,1,0,0,0,2,1,0,0,2,3,1,2,1,0,0,0,2,1,0,0,0,2,1,0,0,0,0,0,2,1,0,0,0,0,2,1,0,0,0,2,3,1,0,2,1,
                            0,2,1,0,0,0,0
                        };
                        Txt_.Lft_to_Rit = false;
                    }
                    else if (Language_n.i == 2)
                    {
                        Q = new byte[] 
                        {
                            35,8,48,40,0,44,8,48,0,43,23,42,0,8,35,25,8,23,0,20,23,8,12,0,28,21,44,0,8,43,21,0,40,31,35,8,0,11,43,0,23,8,0,21
                            ,45,12,8,23,44,0,43,29,12,0,38,43,48,21,3
                        };
                        Q_H = new byte[] 
                        {
                            2,1,2,1,0,2,1,0,0,2,1,0,0,0,2,1,0,0,0,2,1,0,0,0,2,1,0,0,0,2,1,0,2,3,3,1,0,0,0,0,0,0,0,0,0,2,1,0,0,0,2,3,1,0,2,3,3,1,0   
                        };
                        Txt_.Lft_to_Rit = false;
                    }
                    else
                    {
                        Q = new byte[] 
                        {
                            86,100,97,0,111,107,98,112,115,97,110,0,101,111,0,96,93,105,93,99,97,0,2,82,104,97,93,111,97,0,101,106,111,112,93,104,104,0,106,107,115,3
                        };
                        Q_H = new byte[] 
                        {
                            0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0
                        };
                        Txt_.Lft_to_Rit = true;
                    }
                }
                Bazhe[] Bah_ = new Bazhe[Q.Length / 3]; t = 0; Bah_[0] = new Bazhe(0, 0); l = 0;
                for (j = 0; j < Q.Length; j++)
                {
                    t += T_F.Horuf[Q[j]].G_[Q_H[j]].H.Hrf_Dit.Wig;
                    if (t >= Wight__)
                    {
                        while (Q[j] != 0) { j = j - 1; }
                        Bah_[l].b = j - 1; l += 1; Bah_[l] = new Bazhe(j + 1, j + 1); t = 0;
                    }
                }
                if (t > 0) { Bah_[l].b = j - 1; l += 1; }
                Txt_.L_S = new Lin_[l];
                for (i = 0; i < Txt_.L_S.Length; i++)
                {
                    Txt_.L_S[i] = new Lin_(new Harf_[Bah_[i].b - Bah_[i].a + 1]);
                    for (j = Bah_[i].a; j <= Bah_[i].b; j++) { Txt_.L_S[i].L[j - Bah_[i].a] = new Harf_(new byte[] { Q[j], Q_H[j] }); }
                }
                return Txt_;
            }
            //-------------------------------------------------------------------// Fonts Clases
            private class Harf_ { public byte[] H; public Harf_(byte[] H_) { H = H_; } }
            private class Lin_ { public Harf_[] L; public Lin_(Harf_[] L_) { L = L_; } }
            private class Text_ { public bool Hrkt = false; public Lin_[] L_S; public bool Lft_to_Rit = true;}
            private class Bazhe { public int a, b; public Bazhe(int a_Set, int b_Set) { a = a_Set; b = b_Set; } }
            private class Ayhe_Tx_Objects
            {
                public Point[] Points = new Point[10]; public double[] S_H = new double[10];
                public int X_H, X_E, X_M, X_, Harf_H, Harf_E, Harf_, Harf_Timer;
            }
            private class Servis_Objects { public int Y_M, Y_, Lin_n, Lin_Timer;}
            //-------------------------------------------------------------------// Tabdile Horof and Numbers
            byte Harakar_Bhe_Number(string c)
            {
                switch (c)
                {
                    case "ٓ": return 1;
                    case "ً": return 2;
                    case "ٌ": return 3;
                    case "ٍ": return 4;
                    case "َ": return 5;
                    case "ُ": return 6;
                    case "ِ": return 7;
                    case "ْ": return 8;
                    case "ّ": return 9;
                    case "ٰ": return 10;
                    case "َّ": return 11;
                    case "َٰ": return 12;
                    case "ِّ": return 13;
                    case "ُّ": return 14;
                    case "ٌّ": return 15;
                    case "ٰٓ": return 16;
                    case "ًّ": return 17;
                    case "ٍّ": return 18;
                    default: return 0;
                }
            }
            byte Horuf_Bhe_Number(string c)
            {
                switch (c)
                {
                    case " ": return 0;
                    case "!": return 1;
                    case ",": return 2;
                    case ".": return 3;
                    case "؛": return 4;
                    case "‘": return 5;//"‘"
                    case "۩": return 6;
                    case "ء": return 7;
                    case "ا": return 8;
                    case "إ": return 9;
                    case "أ": return 10;
                    case "آ": return 11;
                    case "ب": return 12;
                    case "پ": return 13;
                    case "ة": return 14;
                    case "ت": return 15;
                    case "ث": return 16;
                    case "ج": return 17;
                    case "چ": return 18;
                    case "ح": return 19;
                    case "خ": return 20;
                    case "د": return 21;
                    case "ذ": return 22;
                    case "ر": return 23;
                    case "ڕ": return 24;
                    case "ز": return 25;
                    case "ژ": return 26;
                    case "س": return 27;
                    case "ش": return 28;
                    case "ص": return 29;
                    case "ض": return 30;
                    case "ط": return 31;
                    case "ظ": return 32;
                    case "ع": return 33;
                    case "غ": return 34;
                    case "ف": return 35;
                    case "ڤ": return 36;
                    case "ق": return 37;
                    case "ك": return 38;
                    case "ک": return 38;
                    case "گ": return 39;
                    case "ل": return 40;
                    case "ڵ": return 41;
                    case "م": return 42;
                    case "ن": return 43;
                    case "ه": return 44;
                    case "و": return 45;
                    case "ؤ": return 46;
                    case "ۆ": return 47;
                    case "ى": return 48;
                    case "ي": return 48;
                    case "ێ": return 49;
                    case "ی": return 48;
                    case "ئ": return 50;
                    case "ۀ": return 51;
                    case "ۛ": return 52;
                    case "ۙ": return 53;
                    case "ۚ": return 54;
                    case "ۖ": return 55;
                    case "ۗ": return 56;
                    case "0": return 57;
                    case "و0": return 57;
                    case "1": return 58;
                    case "و1": return 58;
                    case "2": return 59;
                    case "و2": return 59;
                    case "3": return 60;
                    case "و3": return 60;
                    case "4": return 61;
                    case "و4": return 61;
                    case "5": return 62;
                    case "و5": return 62;
                    case "6": return 63;
                    case "و6": return 63;
                    case "7": return 64;
                    case "و7": return 64;
                    case "8": return 65;
                    case "و8": return 65;
                    case "9": return 66;
                    case "و9": return 66;
                    case "٠": return 57;
                    case "١": return 58;
                    case "٢": return 59;
                    case "٣": return 60;
                    case "٤": return 61;
                    case "٥": return 62;
                    case "٦": return 63;
                    //case "7": return 64;
                    case "٨": return 65;
                    case "٩": return 66;
                    case "A": return 67;
                    case "B": return 68;
                    case "C": return 69;
                    case "D": return 70;
                    case "E": return 71;
                    case "F": return 72;
                    case "G": return 73;
                    case "H": return 74;
                    case "I": return 75;
                    case "J": return 76;
                    case "K": return 77;
                    case "L": return 78;
                    case "M": return 79;
                    case "N": return 80;
                    case "O": return 81;
                    case "P": return 82;
                    case "Q": return 83;
                    case "R": return 84;
                    case "S": return 85;
                    case "T": return 86;
                    case "U": return 87;
                    case "V": return 88;
                    case "W": return 89;
                    case "X": return 90;
                    case "Y": return 91;
                    case "Z": return 92;
                    case "a": return 93;
                    case "b": return 94;
                    case "c": return 95;
                    case "d": return 96;
                    case "e": return 97;
                    case "f": return 98;
                    case "g": return 99;
                    case "h": return 100;
                    case "i": return 101;
                    case "j": return 102;
                    case "k": return 103;
                    case "l": return 104;
                    case "m": return 105;
                    case "n": return 106;
                    case "o": return 107;
                    case "p": return 108;
                    case "q": return 109;
                    case "r": return 110;
                    case "s": return 111;
                    case "t": return 112;
                    case "u": return 113;
                    case "v": return 114;
                    case "w": return 115;
                    case "x": return 116;
                    case "y": return 117;
                    case "z": return 118;
                    case ":": return 119;
                    case "`": return 120;
                    case "\"": return 121;
                    case "،": return 2;  //"‘"         
                    case "’": return 123;
                    case "”": return 124;
                    case "“": return 125;
                    case "}": return 126;
                    case "{": return 127;
                    case ")": return 128;
                    case "(": return 129;
                    case "]": return 130;
                    case "[": return 131;
                    default: return 0;
                }
            }
            string Harakar_Of_Number(byte c)
            {
                switch (c)
                {
                    case 1: return "ٓ";
                    case 2: return "ً";
                    case 3: return "ٌ";
                    case 4: return "ٍ";
                    case 5: return "َ";
                    case 6: return "ُ";
                    case 7: return "ِ";
                    case 8: return "ْ";
                    case 9: return "ّ";
                    case 10: return "ٰ";
                    case 11: return "َّ";
                    case 12: return "َٰ";
                    case 13: return "ِّ";
                    case 14: return "ُّ";
                    case 15: return "ٌّ";
                    case 16: return "ٰٓ";
                    case 17: return "ًّ";
                    case 18: return "ٍّ";
                    default: return "";
                }
            }
            string Horuf_Of_Number(byte c)
            {
                switch (c)
                {
                    case 0: return " ";
                    case 1: return "!";
                    case 2: return ",";
                    case 3: return ".";
                    case 4: return "؛";
                    case 5: return "‘";
                    case 6: return "۩";
                    case 7: return "ء";
                    case 8: return "ا";
                    case 9: return "إ";
                    case 10: return "أ";
                    case 11: return "آ";
                    case 12: return "ب";
                    case 13: return "پ";
                    case 14: return "ة";
                    case 15: return "ت";
                    case 16: return "ث";
                    case 17: return "ج";
                    case 18: return "چ";
                    case 19: return "ح";
                    case 20: return "خ";
                    case 21: return "د";
                    case 22: return "ذ";
                    case 23: return "ر";
                    case 24: return "ڕ";
                    case 25: return "ز";
                    case 26: return "ژ";
                    case 27: return "س";
                    case 28: return "ش";
                    case 29: return "ص";
                    case 30: return "ض";
                    case 31: return "ط";
                    case 32: return "ظ";
                    case 33: return "ع";
                    case 34: return "غ";
                    case 35: return "ف";
                    case 36: return "ڤ";
                    case 37: return "ق";
                    case 38: return "ک";
                    case 39: return "گ";
                    case 40: return "ل";
                    case 41: return "ڵ";
                    case 42: return "م";
                    case 43: return "ن";
                    case 44: return "ه";
                    case 45: return "و";
                    case 46: return "ؤ";
                    case 47: return "ۆ";
                    case 48: return "ی";
                    case 49: return "ێ";
                    case 50: return "ئ";
                    case 51: return "ۀ";
                    case 52: return "ۛ";
                    case 53: return "ۙ";
                    case 54: return "ۚ";
                    case 55: return "ۖ";
                    case 56: return "ۗ";
                    case 57: return "0";
                    case 58: return "1";
                    case 59: return "2";
                    case 60: return "3";
                    case 61: return "4";
                    case 62: return "5";
                    case 63: return "6";
                    case 64: return "7";
                    case 65: return "8";
                    case 66: return "9";
                    case 67: return "A";
                    case 68: return "B";
                    case 69: return "C";
                    case 70: return "D";
                    case 71: return "E";
                    case 72: return "F";
                    case 73: return "G";
                    case 74: return "H";
                    case 75: return "I";
                    case 76: return "J";
                    case 77: return "K";
                    case 78: return "L";
                    case 79: return "M";
                    case 80: return "N";
                    case 81: return "O";
                    case 82: return "P";
                    case 83: return "Q";
                    case 84: return "R";
                    case 85: return "S";
                    case 86: return "T";
                    case 87: return "U";
                    case 88: return "V";
                    case 89: return "W";
                    case 90: return "X";
                    case 91: return "Y";
                    case 92: return "Z";
                    case 93: return "a";
                    case 94: return "b";
                    case 95: return "c";
                    case 96: return "d";
                    case 97: return "e";
                    case 98: return "f";
                    case 99: return "g";
                    case 100: return "h";
                    case 101: return "i";
                    case 102: return "j";
                    case 103: return "k";
                    case 104: return "l";
                    case 105: return "m";
                    case 106: return "n";
                    case 107: return "o";
                    case 108: return "p";
                    case 109: return "q";
                    case 110: return "r";
                    case 111: return "s";
                    case 112: return "t";
                    case 113: return "u";
                    case 114: return "v";
                    case 115: return "w";
                    case 116: return "x";
                    case 117: return "y";
                    case 118: return "z";
                    case 119: return ":";
                    case 120: return "`";
                    case 121: return "\"";
                    case 123: return "’";
                    case 124: return "”";
                    case 125: return "“";
                    case 126: return "}";
                    case 127: return "{";
                    case 128: return ")";
                    case 129: return "(";
                    case 130: return "]";
                    case 131: return "[";
                    default: return ""; 
                }
            }
        }
        #endregion
        #region   ---------------------------------------------------   Objects   ----------------------------------
        public class My_Form : Form
        {
            public System.ComponentModel.IContainer components = null;
            protected override void Dispose(bool disposing)
            {
                if (disposing && (components != null))
                {
                    components.Dispose();
                }
                base.Dispose(disposing);
            }
            public My_Form()
            {
                this.components = new System.ComponentModel.Container();
                System.ComponentModel.ComponentResourceManager resources =
                    new System.ComponentModel.ComponentResourceManager(typeof(My_Form));
                ////////////////////////////////                
                this.Home = new Form_Home(); this.Juzh = new My_Page(); this.Surhe = new My_Page();
                this.Nzul = new My_Page(); this.Ayhe = new My_Page(); this.Ayhe_Tx = new My_Page();
                this.Tarjumhe = new My_Page(); this.Tafsir = new My_Page();
                this.Player_Quran_Panel = new My_Page(); this.Player_Tarjumhe_Panel = new My_Page();
                ////////////////////////////////
                this.SuspendLayout();
                ////////////////////////////////                
                this.Controls.Add(Juzh); this.Controls.Add(Surhe);
                this.Controls.Add(Nzul); this.Controls.Add(Ayhe); this.Controls.Add(Ayhe_Tx);
                this.Controls.Add(Tarjumhe); this.Controls.Add(Tafsir);
                this.Controls.Add(Player_Quran_Panel); this.Controls.Add(Player_Tarjumhe_Panel);
                ////////////////////////////////
                // 
                // My_Form
                // 
                this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
                this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
                this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
                this.ClientSize = new System.Drawing.Size(909, 496);
                this.ControlBox = false;
                this.Cursor = System.Windows.Forms.Cursors.Arrow;
                this.ForeColor = System.Drawing.Color.Black;
                this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                this.MaximizeBox = false;
                this.MinimizeBox = false;
                this.Name = "My_Form";
                this.Enabled = true; this.Visible = true;
                this.ShowIcon = false; this.Opacity = 1;
                this.ShowInTaskbar = false;
                this.TopMost = true;
                this.BackColor = System.Drawing.Color.Black;
                this.TransparencyKey = System.Drawing.Color.Black;
                this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
                this.SizeChanged += Form_Change;
                this.LocationChanged += Form_Change;
                this.BackColorChanged += Form_Change;
                this.EnabledChanged += Form_Change;
                this.ResumeLayout(false);
            }
            public void Form_Change(object s, EventArgs e)
            {
                this.BackColor = System.Drawing.Color.Black;
                this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
                this.Cursor = System.Windows.Forms.Cursors.Arrow;
                this.ForeColor = System.Drawing.Color.Black;
                this.Enabled = true; this.Visible = true;
                this.TopMost = true;
                this.TransparencyKey = System.Drawing.Color.Black;
                this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            }
            public My_Page Juzh, Surhe, Nzul, Ayhe, Ayhe_Tx, Tarjumhe, Tafsir, Player_Quran_Panel, Player_Tarjumhe_Panel;
            public Form_Home Home;
            public class Details_Controls
            {
                public Details_Controls(Point This_Point_Set, Size This_Size_Set, int Name_H_Set, int Control_W_Set
                    , char Control_Botom_Or_Left_Set)
                {
                    This_Point = This_Point_Set; This_Size = This_Size_Set; Name_H = Name_H_Set; Control_W = Control_W_Set;
                    Control_Botom_Or_Left = Control_Botom_Or_Left_Set;
                }
                public Point This_Point; public Size This_Size; public int Name_H, Control_W;
                public char Control_Botom_Or_Left = 'B';
            }
            public class bool__ { public bool b;}
            public class int__ { public int i;}
            public class double__ { public double d;}
            public class Color__ { public Color c;}
            public delegate void Canges(My_Page Sender);
            public delegate void Even(My_Page Sender, bool Heg);
            public class Canges__ { public Canges C;}
            public class Even__ { public Even C;}
            public class Siz { public int Height, Width; public Siz(int W, int H) { Height = H; Width = W; } }
            public class My_Page : PictureBox
            {
                public My_Page()
                {
                    // 
                    // My_PictureBox
                    // 
                    this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
                    this.Location = new System.Drawing.Point(1, 1);
                    this.Name = "My_PictureBox";
                    this.Size = new System.Drawing.Size(5, 5);
                    this.MinimumSize = new Size(1, 1);
                    this.BackColor = System.Drawing.Color.Transparent;
                    this.Cursor = System.Windows.Forms.Cursors.Arrow;
                    this.Enabled = true; this.Visible = true;
                    this.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
                    this.TabIndex = 2;
                    this.TabStop = false;
                }
                //---------------------------------------------------------------// Set 
                private class Set_BackColor_To_Other
                {
                    My_Page Iam, Obj;
                    public Set_BackColor_To_Other(My_Page Iam_Set, My_Page Obj_Set)
                    { Iam = Iam_Set; Obj = Obj_Set; Obj.BackColor = Iam.BackColor; Iam.BackColorChanged += Iam_BackColorChanged; }
                    void Iam_BackColorChanged(object s, EventArgs e) { Obj.BackColor = Iam.BackColor; }
                }
                private class Set_Siz_Loc_To_Other
                {
                    My_Page Iam, Obj;
                    public Set_Siz_Loc_To_Other(My_Page Iam_Set, My_Page Obj_Set)
                    {
                        Iam = Iam_Set; Obj = Obj_Set; Iam.SizeChanged += Iam_SizeChanged; Iam.LocationChanged += Iam_LocationChanged;
                        Obj.Size = Iam.Size; Obj.Location = Iam.Location;
                    }
                    public void Remve_Loc_Set() { Iam.LocationChanged -= Iam_LocationChanged; }
                    public void Remve_Siz_Set() { Iam.SizeChanged -= Iam_SizeChanged; }
                    void Iam_SizeChanged(object s, EventArgs e) { Obj.Size = Iam.Size; }
                    void Iam_LocationChanged(object s, EventArgs e) { Obj.Location = Iam.Location; }
                }
                //---------------------------------------------------------------// Baise Object s Create
                private class Base_HScrollBar
                {
                    My_Page Iam, Pic_Back; bool WE = true; double V = 0; Bitmap I; public Canges__ Event_Sent = new Canges__(); bool__ Enable__;
                    public void Create_It(My_Page Iam_Set, bool WE_Set, bool__ Enable_Set, My_Page Pic_Back_set)
                    {
                        this.Iam = Iam_Set; WE = WE_Set; Pic_Back = Pic_Back_set; Enable__ = Enable_Set; Create_Imag_Back();
                        this.Iam.SizeChanged += This_ReSize; Iam.DockChanged += This_ReSize;
                        this.Iam.MouseDown += This_MouseDown; this.Iam.MouseUp += This_MouseUp;
                        if (Pic_Back != null) { this.Pic_Back.MouseDown += Pic__MouseDown; this.Pic_Back.MouseUp += Pic__MouseUp; }
                    }
                    void This_ReSize(object s, EventArgs e) { I = null; Create_Imag_Back(); }
                    void Create_Imag_Back()
                    {
                        I = new Bitmap(this.Iam.Width, this.Iam.Height); Graphics.FromImage(I).Clear(Color.Black); int i, j, k, x, y;
                        if (WE == true)
                        {
                            i = this.Iam.Height / 3;
                            for (j = 3; j <= i; j++)
                                I_Lin(Color.FromArgb(0, 0, 0, 0), this.Iam.Height / 2, j, this.Iam.Width - (this.Iam.Height / 2) - 1, j);
                            i = this.Iam.Height; j = this.Iam.Height / 2; y = (this.Iam.Width / 2) - 1;
                            y = (this.Iam.Height / 3) - 3; x = ((this.Iam.Width / 2));
                            while (j < x)
                            {
                                for (k = 0; k <= y; k++)
                                {
                                    I_Lin(Color.FromArgb(0, 0, 0, 0), j + k, 3, j + k, (this.Iam.Height / 2) - 1);
                                    I_Lin(Color.FromArgb(0, 0, 0, 0), this.Iam.Width - 1 - k - j, 3
                                        , this.Iam.Width - 1 - k - j, (this.Iam.Height / 2) - 1);
                                }
                                j += i;
                            }
                        }
                        else
                        {
                            i = this.Iam.Width / 3;
                            for (j = 3; j <= i; j++)
                                I_Lin(Color.FromArgb(0, 0, 0, 0), j, this.Iam.Width / 2, j, this.Iam.Height - (this.Iam.Width / 2) - 1);
                            i = this.Iam.Width; j = this.Iam.Width / 2; y = (this.Iam.Height / 2) - 1;
                            y = (this.Iam.Width / 3) - 3; x = ((this.Iam.Height / 2));
                            while (j < x)
                            {
                                for (k = 0; k <= y; k++)
                                {
                                    I_Lin(Color.FromArgb(0, 0, 0, 0), 3, j + k, (this.Iam.Width / 2) - 1, j + k);
                                    I_Lin(Color.FromArgb(0, 0, 0, 0), 3, this.Iam.Height - 1 - k - j
                                        , (this.Iam.Width / 2) - 1, this.Iam.Height - 1 - k - j);
                                }
                                j += i;
                            }
                        }
                        Create_Imag();
                    }
                    void I_Lin(Color c, int x1, int y1, int x2, int y2)
                    {
                        int w, h; w = x2 - x1; if (w < 0) w = -w; h = y2 - y1; if (h < 0) h = -h;
                        if (w > h) { w = x2 - x1; h = y2 - y1; for (y2 = x1; y2 <= x2; y2++) I.SetPixel(y2, y1 + ((h * (y2 - x1)) / w), c); }
                        else { h = y2 - y1; w = x2 - x1; for (x2 = y1; x2 <= y2; x2++) I.SetPixel(x1 + ((w * (x2 - y1)) / h), x2, c); }
                    }
                    void I_Rectangle(Color c, int x, int y, int w, int h) { for (int i = 0; i < w; i++)for (int j = 0; j < h; j++)I.SetPixel(x + i, y + j, c); }
                    void I_Mosalas_NS(Color c, int x, int y, int h)
                    { int j, t; for (int i = 0; i < h; i++) { t = x + i; try { for (j = (x - i); j <= t; j++)I.SetPixel(j, y + i, c); } catch { } } }
                    void I_Mosalas_WE(Color c, int x, int y, int w)
                    { int j, t; for (int i = 0; i < w; i++) { t = y + i; for (j = (y - i); j <= t; j++)I.SetPixel(x + i, j, c); } }
                    void Create_Imag()
                    {
                        int i, j; Graphics G = Graphics.FromImage(I);
                        if (WE == true)
                        {
                            i = (this.Iam.Height / 2) - 3; j = (int)((this.Iam.Height / 2) + (V * (this.Iam.Width - this.Iam.Height)));
                            G.FillRectangle(new SolidBrush(Color.Black), 0, (this.Iam.Height / 2) + 1, this.Iam.Width, (this.Iam.Height / 2) - 2);
                            I_Mosalas_NS(Color.FromArgb(0, 0, 0, 0), j, (I.Height / 2) + 1, i);
                        }
                        else
                        {
                            i = (this.Iam.Width / 2) - 3; j = (int)((this.Iam.Width / 2) + (V * (this.Iam.Height - this.Iam.Width)));
                            G.FillRectangle(new SolidBrush(Color.Black), (this.Iam.Width / 2) + 1, 0, (this.Iam.Width / 2) - 2, this.Iam.Height);
                            I_Mosalas_WE(Color.FromArgb(0, 0, 0, 0), (I.Width / 2) + 1, j, i);
                        }
                        this.Iam.Image = I;
                    }
                    void This_MouseDown(object s, MouseEventArgs e)
                    {
                        if (Enable__ != null) { if (Enable__.b == true) { this.Iam.MouseMove += This_MouseMove; MouseMove_Tabhe(e.Location); } }
                        else { this.Iam.MouseMove += This_MouseMove; MouseMove_Tabhe(e.Location); }
                    }
                    void This_MouseUp(object s, MouseEventArgs e) { this.Iam.MouseMove -= This_MouseMove; }
                    void This_MouseMove(object s, MouseEventArgs e) { MouseMove_Tabhe(e.Location); }
                    void Pic__MouseDown(object s, MouseEventArgs e)
                    {
                        if (Enable__ != null)
                        {
                            if (Enable__.b == true)
                            {
                                if (Pic_Back.Size.Width == Iam.Size.Width & Pic_Back.Size.Height == Iam.Size.Height)
                                { this.Pic_Back.MouseMove += This_MouseMove; MouseMove_Tabhe(e.Location); }
                                else { this.Pic_Back.MouseMove += Pic__MouseMove; MouseMove_Tabhe(new Point(e.X - Pic_Back.Left, e.Y - Pic_Back.Top)); }
                            }
                        }
                        else
                        {
                            if (Pic_Back.Size.Width == Iam.Size.Width & Pic_Back.Size.Height == Iam.Size.Height)
                            { this.Pic_Back.MouseMove += This_MouseMove; MouseMove_Tabhe(e.Location); }
                            else { this.Pic_Back.MouseMove += Pic__MouseMove; MouseMove_Tabhe(new Point(e.X - Pic_Back.Left, e.Y - Pic_Back.Top)); }
                        }
                    }
                    void Pic__MouseUp(object s, MouseEventArgs e)
                    { this.Pic_Back.MouseMove -= This_MouseMove; this.Pic_Back.MouseMove -= Pic__MouseMove; }
                    void Pic__MouseMove(object s, MouseEventArgs e) { MouseMove_Tabhe(new Point(e.X - Pic_Back.Left, e.Y - Pic_Back.Top)); }
                    void MouseMove_Tabhe(Point e)
                    {
                        if (WE == true)
                        {
                            if (e.X < (this.Iam.Height / 2)) e.X = (this.Iam.Height / 2);
                            if (e.X >= (this.Iam.Width - (this.Iam.Height / 2))) e.X = (this.Iam.Width - (this.Iam.Height / 2)) - 1;
                            V = Taqsim((e.X - (this.Iam.Height / 2)), this.Iam.Width - this.Iam.Height);
                            Create_Imag(); if (Event_Sent.C != null) Event_Sent.C(Iam);
                        }
                        else
                        {
                            if (e.Y < (this.Iam.Width / 2)) e.Y = (this.Iam.Width / 2);
                            if (e.Y >= (this.Iam.Height - (this.Iam.Width / 2))) e.Y = (this.Iam.Height - (this.Iam.Width / 2)) - 1;
                            V = Taqsim((e.Y - (this.Iam.Width / 2)), this.Iam.Height - this.Iam.Width);
                            Create_Imag(); if (Event_Sent.C != null) Event_Sent.C(Iam);
                        }
                    }
                    double Taqsim(double a, double b) { return a / b; }
                    public double Vlume_Double { get { return V; } set { V = value; if (V > 0.999998)V = 0.999998; else if (V < 0)V = 0; Create_Imag(); } }
                    public int Get(int x_hom, int x_end) { return (int)(x_hom + (V * (x_end - x_hom + 1))); }
                    public bool WE__ { set { if (WE != value) { WE = value; } } get { return WE; } }
                }
                private class Base_Icon_Play
                {
                    My_Page Iam, Pic_Back; Bitmap[] I_ = new Bitmap[2]; public Canges__ My_Clice = new Canges__(); bool__ Enable__;
                    public void Create_It(My_Page Iam_Set, My_Page Pic_Back_Set, bool__ Enable_Set)
                    {
                        Iam = Iam_Set; Pic_Back = Pic_Back_Set; Iam.Click += Iam_I__Click; if (Pic_Back != null) { Pic_Back.Click += Iam_I__Click; }
                        Enable__ = Enable_Set; Creat_Images(); Iam.SizeChanged += This_Resize; Iam.DockChanged += This_Resize;
                    }
                    void This_Resize(object s, EventArgs e) { Creat_Images(); }
                    void Creat_Images()
                    {
                        I_[0] = new Bitmap(Iam.Width, Iam.Height); Graphics.FromImage(I_[0]).Clear(Color.Black); I_[1] = new Bitmap(I_[0]);
                        int i, j, k, t;
                        for (i = 2; i < I_[0].Width; i++)
                        {
                            t = ((i * I_[0].Height) / I_[0].Width) / 2;
                            for (j = t; j < (I_[0].Height - t); j++)
                            {
                                k = 255 - (int)(150 + (40 * Math.Sin(((i * 3.1415) / I_[0].Width)))
                                    + (60 * Math.Sin(((j - t) * 3.1415) / (I_[0].Height - t))));
                                I_[0].SetPixel(i, j, Color.FromArgb(k, 0, 0, 0));
                            }
                        }
                        t = I_[1].Width / 3;
                        for (i = 2; i <= t; i++)
                            for (j = 1; j < (I_[1].Height - 1); j++)
                            {
                                k = 255 - (int)(170 + (30 * Math.Sin((((i - 1) * 3.1415) / (t - 1)))) + (50 * Math.Sin((j * 3.1415) / I_[1].Height)));
                                I_[1].SetPixel(i, j, Color.FromArgb(k, 0, 0, 0)); I_[1].SetPixel(I_[1].Width - 1 - i, j, Color.FromArgb(k, 0, 0, 0));
                            }
                        if (Iam.Image != I_[0]) Iam.Image = I_[0]; else Iam.Image = I_[1];
                    }
                    void Iam_I__Click(object s, EventArgs e)
                    {
                        if (Enable__ != null)
                        {
                            if (Enable__.b == true)
                            { if (Iam.Image != I_[0]) Iam.Image = I_[0]; else Iam.Image = I_[1]; if (My_Clice.C != null) My_Clice.C(Iam); }
                        }
                        else { if (Iam.Image != I_[0]) Iam.Image = I_[0]; else Iam.Image = I_[1]; if (My_Clice.C != null) My_Clice.C(Iam); }
                    }
                    public bool Get_Clice_ON() { if (Iam.Image == I_[1])return true; else return false; }
                }
                private class Base_Icon_T_B_L_R
                {
                    My_Page Iam, PicBack; Bitmap I; public Canges__ My_Click = new Canges__();
                    public void My_Create_It(My_Page Iam_Set, My_Page PicBack_Set)
                    {
                        Iam = Iam_Set; PicBack = PicBack_Set; Create_Image(); Iam.Click += Iam_Click_; PicBack.Click += Iam_Click_;
                        Iam.DockChanged += Iam_SizeChanged_or_DockChanged; Iam.SizeChanged += Iam_SizeChanged_or_DockChanged;
                    }
                    void Iam_Click_(object s, EventArgs e) { if (My_Click.C != null)My_Click.C(Iam); }
                    void Iam_SizeChanged_or_DockChanged(object s, EventArgs e) { Create_Image(); }
                    void Create_Image()
                    {
                        I = new Bitmap(Iam.Width, Iam.Height); Graphics G = Graphics.FromImage(I);
                        G.Clear(Color.Black); int i, j, k1, k2;
                        if (Iam.Dock == DockStyle.Right)
                        {
                            for (i = 2; i < I.Width; i++)
                            { k1 = ((i * I.Height) / I.Width) / 2; k2 = I.Height - k1; for (j = k1; j < k2; j++) I.SetPixel(i, j, Color.FromArgb(0, 0, 0, 0)); }
                        }
                        else if (Iam.Dock == DockStyle.Left)
                        {
                            for (i = 2; i < I.Width; i++)
                            { k1 = ((i * I.Height) / I.Width) / 2; k2 = I.Height - k1; for (j = k1; j < k2; j++)I.SetPixel(I.Width - 1 - i, j, Color.FromArgb(0, 0, 0, 0)); }
                        }
                        else if (Iam.Dock == DockStyle.Top)
                        {
                            for (i = 2; i < I.Height; i++)
                            { k1 = ((i * I.Width) / I.Height) / 2; k2 = I.Width - k1; for (j = k1; j < k2; j++) I.SetPixel(j, I.Height - 1 - i, Color.FromArgb(0, 0, 0, 0)); }
                        }
                        else if (Iam.Dock == DockStyle.Bottom)
                        {
                            for (i = 2; i < I.Height; i++)
                            { k1 = ((i * I.Width) / I.Height) / 2; k2 = I.Width - k1; for (j = k1; j < k2; j++) I.SetPixel(j, i, Color.FromArgb(0, 0, 0, 0)); }
                        }
                        Iam.Image = I;
                    }
                }
                private class Base_Icon_Vaise
                {
                    My_Page Iam, Pic_Back; Bitmap I; public Canges__ Event_Move = new Canges__(); double V = 1.0;
                    public void My_Create_It(My_Page Iam_Set, My_Page Pic_Back_Set)
                    {
                        Iam = Iam_Set; Pic_Back = Pic_Back_Set; Iam.SizeChanged += This_Resize;
                        Create_Image(); this.Iam.MouseDown += This_MouseDown; this.Iam.MouseUp += This_MouseUp; Iam.DockChanged += This_Resize;
                        if (Pic_Back != null) { this.Pic_Back.MouseDown += Pic__MouseDown; this.Pic_Back.MouseUp += Pic__MouseUp; }
                    }
                    void This_Resize(object s, EventArgs e) { Create_Image(); }
                    void Create_Image()
                    {
                        I = new Bitmap(Iam.Width, Iam.Height); Graphics G = Graphics.FromImage(I); G.Clear(Color.Black);
                        int i, j, k, t, n, v1, v2; t = I.Height / 3;
                        for (i = 1; i < 7; i++)
                        {
                            for (j = t; j < (I.Height - t); j++)
                            { k = 255 - (120 + (int)(100 * Math.Sin((3.1415 * (j - t)) / (t + 1)))); I.SetPixel(i, j, Color.FromArgb(k, 0, 0, 0)); }
                        }
                        v1 = (I.Height / 3); v2 = 11;
                        for (i = 7; i < 18; i++)
                        {
                            t = (v1 * v2) / 11; v2 -= 1;
                            for (j = t; j < (I.Height - t); j++)
                            {
                                k = 255 - (130 + (int)(15 * Math.Sin((3.1415 * (i - 7)) / 12))
                                    + (int)(75 * Math.Sin((3.1415 * (j - t)) / (I.Height - (t * 2)))));
                                I.SetPixel(i, j, Color.FromArgb(k, 0, 0, 0));
                            }
                        }
                        t = I.Width - 5; i = I.Height / 3;
                        for (j = i; j < (I.Height - i); j++)
                        {
                            k = 255 - (120 - (int)(70 * Math.Sin((3.1415 * (j - i)) / (i + 1))));
                            for (n = 23; n <= t; n++)
                                I.SetPixel(n, j, Color.FromArgb(k, 0, 0, 0));
                        }
                        Iam.Image = I; MouseMove_Tabhe();
                    }
                    void This_MouseDown(object s, MouseEventArgs e)
                    {
                        this.Iam.MouseMove += This_MouseMove;
                        int X = e.X; if (X < 23) X = 23; else if (X > (I.Width - 5)) X = (I.Width - 5);
                        V = Taqsim(X - 23, I.Width - 28); MouseMove_Tabhe();
                    }
                    void This_MouseUp(object s, MouseEventArgs e) { this.Iam.MouseMove -= This_MouseMove; }
                    void This_MouseMove(object s, MouseEventArgs e)
                    {
                        int X = e.X; if (X < 23) X = 23; else if (X > (I.Width - 5)) X = (I.Width - 5);
                        V = Taqsim(X - 23, I.Width - 28); MouseMove_Tabhe();
                    }
                    void Pic__MouseDown(object s, MouseEventArgs e)
                    {
                        int X;
                        if (Pic_Back.Size.Width == Iam.Size.Width & Pic_Back.Size.Height == Iam.Size.Height)
                        { this.Pic_Back.MouseMove += This_MouseMove; X = e.X; }
                        else { this.Pic_Back.MouseMove += Pic__MouseMove; X = e.X - Pic_Back.Left; }
                        if (X < 23) X = 23; else if (X > (I.Width - 5)) X = (I.Width - 5);
                        V = Taqsim(X - 23, I.Width - 28); MouseMove_Tabhe();
                    }
                    void Pic__MouseUp(object s, MouseEventArgs e)
                    { this.Pic_Back.MouseMove -= This_MouseMove; this.Pic_Back.MouseMove -= Pic__MouseMove; }
                    void Pic__MouseMove(object s, MouseEventArgs e)
                    {
                        int X = e.X - Pic_Back.Left; if (X < 23) X = 23; else if (X > (I.Width - 5)) X = (I.Width - 5);
                        V = Taqsim(X - 22, I.Width - 27); MouseMove_Tabhe();
                    }
                    static double Taqsim(double a, double b) { return a / b; }
                    void MouseMove_Tabhe()
                    {
                        int i, j, k, t, n; i = I.Height / 3; t = I.Width - 5;
                        for (j = i; j < (I.Height - i); j++)
                        {
                            k = 255 - (120 - (int)(70 * Math.Sin((3.1415 * (j - i)) / (i + 1))));
                            for (n = 23; n <= t; n++) I.SetPixel(n, j, Color.FromArgb(k, 0, 0, 0));
                        }
                        t = (int)(23 + ((I.Width - 28) * V));
                        for (j = i; j < (I.Height - i); j++)
                        {
                            k = 255 - (170 + (int)(85 * Math.Sin((3.1415 * (j - i)) / (i + 1))));
                            for (n = 23; n <= t; n++) I.SetPixel(n, j, Color.FromArgb(k, 0, 0, 0));
                        }
                        Iam.Image = I; if (Event_Move.C != null) Event_Move.C(Iam);
                    }
                    public double Valume_Double
                    { set { V = value; if (V < 0)V = 0; else if (V > 1)V = 1; MouseMove_Tabhe(); } get { return V; } }
                    public int Get(int Max) { return (int)((Max + 1) * V); }
                }
                private class Base_BackColor
                {
                    My_Page Iam; bool On_ = false; Color__ C_1, C_2, C_Desable; bool__ Enable__;
                    public void Create_It(My_Page Iam_Set, Color__ C_1_Set, Color__ C_2_Set, Color__ C_Desable_Set, bool__ Enable_Set)
                    {
                        Iam = Iam_Set; C_1 = C_1_Set; C_2 = C_2_Set; C_Desable = C_Desable_Set; Enable__ = Enable_Set; Iam.BackColor = C_1.c;
                        Iam.MouseEnter += Iam_MouseEnter; Iam.MouseLeave += Iam_MouseLeave;
                        if (Enable__ != null) if (Enable__.b == false) Iam.BackColor = C_Desable.c;
                    }
                    void Iam_MouseEnter(object S, EventArgs e)
                    {
                        if (Enable__ != null) { if (Enable__.b == true) { Iam.BackColor = C_2.c; On_ = true; } }
                        else { Iam.BackColor = C_2.c; On_ = true; }
                    }
                    void Iam_MouseLeave(object S, EventArgs e)
                    {
                        if (Enable__ != null) { if (Enable__.b == true) { Iam.BackColor = C_1.c; } else { Iam.BackColor = C_Desable.c; } }
                        else { Iam.BackColor = C_1.c; }
                        On_ = false;
                    }
                    public void Color_Set()
                    {
                        if (Enable__ != null)
                        {
                            if (Enable__.b == true) { if (On_ == true) Iam.BackColor = C_2.c; else Iam.BackColor = C_1.c; }
                            else Iam.BackColor = C_Desable.c;
                        }
                        else
                        { if (On_ == true) Iam.BackColor = C_2.c; else Iam.BackColor = C_1.c; }
                    }
                    public void Set_Object_Events(My_Page Obj) { Obj.MouseEnter += Iam_MouseEnter; Obj.MouseLeave += Iam_MouseLeave; }
                }
                private class Base_Color_to_Color
                {
                    My_Page Iam; Color__ Col_1, Col_2; public Timer Timer_; public bool Tim_ = false;
                    public void Create_It(My_Page Iam_Set, Color__ Color_1, Color__ Color_2)
                    {
                        Iam = Iam_Set; Col_1 = Color_1; Col_2 = Color_2; Timer_ = new Timer(); Timer_.Interval = 40;
                        Timer_.Tick += Timer_Tick; Iam.MouseLeave += Iam_MouseLeave; Iam.MouseEnter += Iam_MouseEnter; Iam.BackColor = Col_2.c;
                    }
                    void Iam_MouseLeave(object s, EventArgs e) { Tim_ = false; i = 5; g = -1; }
                    void Iam_MouseEnter(object s, EventArgs e) { Tim_ = true; Timer_.Enabled = true; }
                    int i = 0, g = 1;
                    void Timer_Tick(object s, EventArgs e)
                    {
                        i += g; if (i <= 0) g = -g; else if (i >= 10) g = -g;
                        Iam.BackColor = Color.FromArgb(Col_2.c.R + (((Col_1.c.R - Col_2.c.R) * i) / 10)
                                                , Col_2.c.G + (((Col_1.c.G - Col_2.c.G) * i) / 10), Col_2.c.B + (((Col_1.c.B - Col_2.c.B) * i) / 10));
                        if (Tim_ == false) { if (i == 0) { Timer_.Enabled = false; } }
                    }
                    public void Set_Color()
                    {
                        Iam.BackColor = Color.FromArgb(Col_2.c.R + (((Col_1.c.R - Col_2.c.R) * i) / 10)
                                                , Col_2.c.G + (((Col_1.c.G - Col_2.c.G) * i) / 10), Col_2.c.B + (((Col_1.c.B - Col_2.c.B) * i) / 10));
                    }
                    public void Set_Object_Events(My_Page Obj) { Obj.MouseLeave += Iam_MouseLeave; Obj.MouseEnter += Iam_MouseEnter; }
                }
                private class Base_Dinamic_Color
                {
                    Base_Color_to_Color Ia = new Base_Color_to_Color(); Color__ C_1, C_2; int x = 5, h = 250;
                    public void Create_It(My_Page Iam_Set, int x_color, int H_color)
                    {
                        C_1 = new Color__(); C_2 = new Color__(); x = x_color; h = H_color;
                        C_2.c = Color.FromArgb(x + h, x, x); C_1.c = Color.FromArgb(C_2.c.R / 3, C_2.c.G / 3, C_2.c.B / 3);
                        Ia.Create_It(Iam_Set, C_1, C_2); Ia.Timer_.Tick += Timer__Tick;
                    }
                    byte a = 70, b = 0, c = 0;
                    void Timer__Tick(object s, EventArgs e)
                    {
                        if (Ia.Tim_ == true) { Get_ColorNow(); C_2.c = Color.FromArgb(x + ((h * a) / 70), x + ((h * b) / 70), x + ((h * c) / 70)); }
                        else
                        {
                            C_2.c = Color.FromArgb(x + h, x, x); C_1.c = Color.FromArgb(C_2.c.R / 3, C_2.c.G / 3, C_2.c.B / 3);
                        }
                    }
                    void Get_ColorNow()
                    {
                        if (a == 70) { if (c > 0) { c -= 1; } else if (b < 70) { b += 1; } else a -= 1; }
                        else if (b == 70) { if (a > 0) { a -= 1; } else if (c < 70) { c += 1; } else b -= 1; }
                        else if (c == 70) { if (b > 0) { b -= 1; } else if (a < 70) { a += 1; } else c -= 1; }
                    }
                    public void Set_Object_Events(My_Page Obj) { Ia.Set_Object_Events(Obj); }
                }
                private class Base_BackColor_Sinuses
                {
                    My_Page Iam; Timer Timer__; Color__ Col;
                    public void Create_It(My_Page Iam_Set, Color__ Color_Set, byte Sin_Darsad)
                    {
                        Iam = Iam_Set; Iam.MouseEnter += Movse__Enter; Iam.MouseLeave += Movse__Leave; Col = Color_Set; Min = 100 - Sin_Darsad;
                        Timer__ = new Timer(); Timer__.Interval = 40; Timer__.Tick += Timer_Tick; Timer__.Enabled = true; Iam.BackColor = Col.c;
                        if (Min < 1) Min = 1; else if (Min > 97) Min = 97;
                    }
                    void Movse__Enter(object s, EventArgs e) { Timer__.Enabled = false; Iam.BackColor = Col.c; }
                    void Movse__Leave(object s, EventArgs e) { Timer__.Enabled = true; }
                    int i = 100, g = -1, Min = 70;
                    void Timer_Tick(object s, EventArgs e)
                    {
                        i += g; if (i >= 100) g = -g; else if (i <= Min) g = -g;
                        Iam.BackColor = Color.FromArgb((Col.c.R * i) / 100, (Col.c.G * i) / 100, (Col.c.B * i) / 100);
                    }
                    public void Set_Color() { Iam.BackColor = Color.FromArgb((Col.c.R * i) / 100, (Col.c.G * i) / 100, (Col.c.B * i) / 100); }
                    public void Set_Of_Othr_Event(My_Page Obj) { Obj.MouseEnter += Movse__Enter; Obj.MouseLeave += Movse__Leave; }
                }
                private class Base_Mouse_Move_For_Obj
                {
                    My_Page Iam; Point P1, P2; public Canges Mouse_Move_Event, Mouse_Up_Event; public Cursor Curs_;
                    public Base_Mouse_Move_For_Obj(My_Page Iam_Set, Cursor Curs_Set)
                    {
                        Iam = Iam_Set; Curs_ = Curs_Set; Iam.Cursor = Cursors.Arrow; Iam.MouseDown += Iam_MouseDown; Iam.MouseUp += Iam_MouseUp;
                        Iam.MouseEnter += Iam_MouseEnter; Iam.MouseLeave += Iam_MouseLeave;
                    }
                    void Iam_MouseDown(object s, MouseEventArgs e) { Iam.MouseMove += Iam_MouseMove; P1 = e.Location; }
                    void Iam_MouseUp(object s, MouseEventArgs e)
                    { Iam.MouseMove -= Iam_MouseMove; Iam.Cursor = Cursors.Arrow; if (Mouse_Up_Event != null)Mouse_Up_Event(Iam); }
                    void Iam_MouseEnter(object s, EventArgs e) { Iam.Cursor = Curs_; }
                    void Iam_MouseLeave(object s, EventArgs e) { Iam.Cursor = Cursors.Arrow; }
                    public int Get_H() { return P2.Y - P1.Y; }
                    public int Get_W() { return P2.X - P1.X; }
                    void Iam_MouseMove(object s, MouseEventArgs e) { P2 = e.Location; if (Mouse_Move_Event != null)Mouse_Move_Event(Iam); }
                }
                //---------------------------------------------------------------// Icon s Create
                private class Create_T_L_R_B_N
                {
                    public My_Page Iam, Top_, Left_, Right_, Botom_, Nmaish_;
                    public Create_T_L_R_B_N(My_Page Iam_Set)
                    {
                        Iam = Iam_Set; Top_ = new My_Page(); Botom_ = new My_Page(); Left_ = new My_Page();
                        Right_ = new My_Page(); Nmaish_ = new My_Page();
                        Iam.Controls.Add(Nmaish_); Iam.Controls.Add(Botom_); Iam.Controls.Add(Top_);
                        Iam.Controls.Add(Left_); Iam.Controls.Add(Right_);
                        Top_.Dock = DockStyle.Top; Botom_.Dock = DockStyle.Bottom; Left_.Dock = DockStyle.Left;
                        Right_.Dock = DockStyle.Right; Nmaish_.Dock = DockStyle.Fill;
                        Top_.Height = Botom_.Height = Left_.Width = Right_.Width = 1;
                    }
                }
                private class Create_Icon_Cover
                {
                    public My_Page Iam, Icon_, Back_; public Create_T_L_R_B_N Iam__, Icon__, Back__; public Color__ Color_Back;
                    public void Create_Cover()
                    {
                        Back_.Width = Icon_.Width = Iam.Width; Iam.SizeChanged += Iam_Resize;
                        Iam__ = new Create_T_L_R_B_N(Iam); Icon__ = new Create_T_L_R_B_N(Icon_); Back__ = new Create_T_L_R_B_N(Back_);
                        Back__.Top_.BackColor = Back__.Botom_.BackColor = Back__.Left_.BackColor = Back__.Right_.BackColor
                            = Color_Back.c;
                    }
                    void Iam_Resize(object s, EventArgs e) { Back_.Width = Icon_.Width = Iam.Width; }
                    public void Set_Color()
                    { Back__.Top_.BackColor = Back__.Botom_.BackColor = Back__.Left_.BackColor = Back__.Right_.BackColor = Color_Back.c; }
                }
                private class Create_Icon_Dinamic__
                {
                    My_Page Iam, Icon_; My_Page Iam_Left_Name, Iam_Name, Icon_Left_Name, Icon_Name; System.Windows.Forms.Timer Timer_;
                    public Canges__ Mouse_Clicke_ = new Canges__();
                    public void Set_Name_(Bitmap Name_Set) { Iam_Name.Image = Name_Set; Iam_Name.Top = (Iam.Height / 2) - (Iam_Name.Height / 2); }
                    public Create_Icon_Dinamic__(My_Page Iam_Set, My_Page Icon_Set, Color__ Color_1_Set, Color__ Color_2_Set, Color C, Color__ Col_Name_Set)
                    {
                        Iam = Iam_Set; Icon_ = Icon_Set; Color_1 = Color_1_Set; Color_2 = Color_2_Set;
                        new Set_Siz_Loc_To_Other(Iam, Icon_);
                        Iam_Name = new My_Page(); Iam_Name.SizeMode = PictureBoxSizeMode.AutoSize; Iam_Name.Left = Iam.Height + 1;
                        Icon_Name = new My_Page(); Icon_Name.Size = new Size(Iam.Width - 12 - Iam.Height, Iam.Height - 2);
                        Icon_Name.Location = new Point(1 + Iam.Height, 1);
                        Iam_Left_Name = new My_Page(); Icon_Left_Name = new My_Page();
                        Iam.Controls.Add(Iam_Name); Iam.Controls.Add(Iam_Left_Name); Icon_.Controls.Add(Icon_Name); Icon_.Controls.Add(Icon_Left_Name);
                        Icon_Left_Name.Size = new Size((Iam.Height * 5) / 7, (Iam.Height * 5) / 7);
                        Icon_Left_Name.Location = new Point((Iam.Height / 2) - (Icon_Left_Name.Height / 2), (Iam.Height / 2) - (Icon_Left_Name.Height / 2));
                        Iam_Left_Name.Size = new Size(Icon_Left_Name.Height / 3, Icon_Left_Name.Height / 3); Iam_Left_Name.SizeMode = PictureBoxSizeMode.CenterImage;
                        Iam_Left_Name.Location = new Point((Iam.Height / 2) - (Iam_Left_Name.Height / 2), (Iam.Height / 2) - (Iam_Left_Name.Height / 2));
                        Timer_ = new Timer(); Timer_.Tick += Timer_Tik; Timer_.Interval = 40; Create_I(C);
                        Iam_Left_Name.MouseLeave += Movse_Leave; Iam_Name.MouseLeave += Movse_Leave;
                        Iam_Left_Name.MouseEnter += Movse_Enter; Iam_Name.MouseEnter += Movse_Enter;
                        Iam_Left_Name.Click += Movse_Clicke; Iam_Name.Click += Movse_Clicke;
                        Icon_Left_Name.MouseLeave += Movse_Leave; Icon_Name.MouseLeave += Movse_Leave; Icon_.MouseLeave += Movse_Leave;
                        Icon_Left_Name.MouseEnter += Movse_Enter; Icon_Name.MouseEnter += Movse_Enter; Icon_.MouseEnter += Movse_Enter;
                        Icon_Left_Name.Click += Movse_Clicke; Icon_Name.Click += Movse_Clicke; Icon_.Click += Movse_Clicke;
                        Icon_.BackColor = Iam_Left_Name.BackColor
                            = Icon_Left_Name.BackColor = Icon_Name.BackColor = Color_1.c; Col_Name = Col_Name_Set;
                        new Set_BackColor_To_Other(Iam_Left_Name, Icon_); new Set_BackColor_To_Other(Iam_Left_Name, Icon_Left_Name);
                        Iam_Name.BackColor = Col_Name.c;
                    }
                    void Movse_Leave(object s, EventArgs e) { Timr__ = false; }
                    void Movse_Enter(object s, EventArgs e) { Timer_.Enabled = true; Timr__ = true; }
                    void Movse_Clicke(object s, EventArgs e) { if (Mouse_Clicke_.C != null) Mouse_Clicke_.C(Iam); }
                    Bitmap[] I = new Bitmap[3]; Color__ Color_1, Color_2, Col_Name;
                    void Create_I(Color c)
                    {

                        I[0] = new Bitmap(Icon_Left_Name.Width, Icon_Left_Name.Width); Graphics.FromImage(I[0]).Clear(Color.FromArgb(0, 0, 0, 0));
                        int i, j, x, s;
                        for (i = 0; i < I[0].Width; i++)
                        {
                            s = (int)((120 * Math.Sin((i * 3.1415) / I[0].Width)) - 60);
                            if (s > -60)
                                for (j = 0; j < I[0].Height; j++)
                                {
                                    x = s + (int)(120 * Math.Sin((j * 3.1415) / I[0].Height)) - 60;
                                    if (x >= 0) I[0].SetPixel(i, j, Color.FromArgb(x, c));
                                }
                        }
                        for (i = 0; i < Iam_Left_Name.Width; i++)
                        {
                            s = 35 + (int)((100 * Math.Sin((i * 3.1415) / Iam_Left_Name.Width)) - 50);
                            if (s > -50)
                                for (j = 0; j < Iam_Left_Name.Width; j++)
                                {
                                    x = s + (int)(100 * Math.Sin((j * 3.1415) / Iam_Left_Name.Width)) - 50;
                                    if (x >= 0)
                                        I[0].SetPixel((I[0].Width / 2) - (Iam_Left_Name.Width / 2) + i, (I[0].Height / 2) - (Iam_Left_Name.Width / 2) + j
                                            , Color.FromArgb(I[0].GetPixel((I[0].Width / 2) - (Iam_Left_Name.Width / 2) + i
                                            , (I[0].Height / 2) - (Iam_Left_Name.Width / 2) + j).A + x, c));
                                    else
                                        I[0].SetPixel((I[0].Width / 2) - (Iam_Left_Name.Width / 2) + i, (I[0].Height / 2) - (Iam_Left_Name.Width / 2) + j
                                            , Color.FromArgb(I[0].GetPixel((I[0].Width / 2) - (Iam_Left_Name.Width / 2) + i
                                            , (I[0].Height / 2) - (Iam_Left_Name.Width / 2) + j).A + 35, c));
                                }
                        }
                        I[0].SetPixel(I[0].Width / 2, I[0].Height / 2, Color.FromArgb(254, 254, 254));
                        I[0].SetPixel((I[0].Width / 2) + 1, I[0].Height / 2, Color.FromArgb(254, 254, 254));
                        I[1] = new Bitmap(I[0]); I[2] = new Bitmap(I[0]);
                        for (i = 0; i < I[0].Width; i++)
                            for (j = 0; j < I[0].Height; j++)
                            {
                                I[0].SetPixel(i, j, Color.FromArgb(I[0].GetPixel(i, j).A / 7, c));
                                I[1].SetPixel(i, j, Color.FromArgb(((I[1].GetPixel(i, j).A * 3) / 7), c));
                            }
                        Iam_Left_Name.Image = I[1]; Icon_Left_Name.Image = I[1];
                    }
                    int i_ = 0, g = 1; bool Timr__ = false;
                    void Timer_Tik(object s, EventArgs e)
                    {
                        i_ += g; if (i_ >= I.Length) { g = -g; i_ += g; } else if (i_ <= 0) { g = -g; }
                        Iam_Left_Name.Image = I[i_]; Icon_Left_Name.Image = I[i_];
                        if (Iam_Name.Left < (11 + Iam.Height) & Timr__ == true)
                        {
                            Iam_Name.Left += 1; int r = Iam_Name.Left - (1 + Iam.Height); Icon_Name.Left = Iam_Name.Left;
                            Icon_Name.BackColor = Color.FromArgb(Color_1.c.R + (((Color_2.c.R - Color_1.c.R) * r) / 10)
                                           , Color_1.c.G + (((Color_2.c.G - Color_1.c.G) * r) / 10), Color_1.c.B + (((Color_2.c.B - Color_1.c.B) * r) / 10));
                        }
                        else if (Timr__ == false)
                        {
                            if (Iam_Name.Left > (1 + Iam.Height))
                            {
                                Iam_Name.Left -= 1; int r = Iam_Name.Left - (1 + Iam.Height); Icon_Name.Left = Iam_Name.Left;
                                Icon_Name.BackColor = Color.FromArgb(Color_1.c.R + (((Color_2.c.R - Color_1.c.R) * r) / 10)
                                           , Color_1.c.G + (((Color_2.c.G - Color_1.c.G) * r) / 10), Color_1.c.B + (((Color_2.c.B - Color_1.c.B) * r) / 10));
                            }
                            else if (i_ == 1) Timer_.Enabled = false;
                        }
                    }
                    public void Set_Color__()
                    {
                        Iam_Left_Name.BackColor = Color_1.c; Iam_Name.BackColor = Col_Name.c;
                        int r = Iam_Name.Left - (1 + Iam.Height);
                        Icon_Name.BackColor = Color.FromArgb(Color_1.c.R + (((Color_2.c.R - Color_1.c.R) * r) / 10)
                            , Color_1.c.G + (((Color_2.c.G - Color_1.c.G) * r) / 10), Color_1.c.B + (((Color_2.c.B - Color_1.c.B) * r) / 10));
                    }
                }
                private class Create_Icon_Dinamic_Col_D : Create_Icon_Cover
                {
                    My_Page Iam_Left_Name, Iam_Name, Icon_Name; System.Windows.Forms.Timer Timer_;
                    public Canges__ Mouse_Clicke_ = new Canges__(); Base_Dinamic_Color Di = new Base_Dinamic_Color();
                    System.Media.SoundPlayer Sond_P = new System.Media.SoundPlayer();
                    public void Set_Name_(Bitmap Name_Set)
                    { Iam_Name.Image = Name_Set; Iam_Name.Top = (Iam__.Nmaish_.Height / 2) - (Iam_Name.Height / 2); }
                    public Create_Icon_Dinamic_Col_D(My_Page Iam_Set, My_Page Icon_Set, My_Page Back_Set, Color__ Color_Back_Set
                        , Color__ Color_1_Set, Color__ Color_2_Set)
                    {
                        Iam = Iam_Set; Icon_ = Icon_Set; Back_ = Back_Set; Color_Back = Color_Back_Set; Color_1 = Color_1_Set; Color_2 = Color_2_Set;
                        Create_Cover(); Iam_Name = new My_Page(); Iam_Name.SizeMode = PictureBoxSizeMode.AutoSize;
                        Iam_Name.Location = new Point(1 + Iam.Height, (Iam__.Nmaish_.Height / 2) - (Iam_Name.Height / 2));
                        Icon_Name = new My_Page(); Icon_Name.Size = new Size(Iam__.Nmaish_.Width - 34 - Iam__.Nmaish_.Height, Iam__.Nmaish_.Height - 2);
                        Icon_Name.Location = new Point(Iam__.Nmaish_.Height + 1, 1);
                        Iam_Left_Name = new My_Page();
                        Iam__.Right_.Width = Icon__.Right_.Width = Back__.Right_.Width = Back__.Nmaish_.Height / 2;
                        Iam__.Nmaish_.Controls.Add(Iam_Name); Iam__.Nmaish_.Controls.Add(Iam_Left_Name); Icon__.Nmaish_.Controls.Add(Icon_Name);
                        Iam_Left_Name.Dock = DockStyle.Left; Iam_Left_Name.Width = Iam__.Nmaish_.Height;
                        Timer_ = new Timer(); Timer_.Tick += Timer_Tik; Timer_.Interval = 40; Create_I();
                        Iam_Left_Name.MouseLeave += Movse_Leave; Iam_Name.MouseLeave += Movse_Leave;
                        Iam_Left_Name.MouseEnter += Movse_Enter; Iam_Name.MouseEnter += Movse_Enter;
                        Iam_Left_Name.Click += Movse_Clicke; Iam_Name.Click += Movse_Clicke;
                        Icon_Name.MouseLeave += Movse_Leave; Icon__.Nmaish_.MouseLeave += Movse_Leave;
                        Icon_Name.MouseEnter += Movse_Enter; Icon__.Nmaish_.MouseEnter += Movse_Enter;
                        Icon_Name.Click += Movse_Clicke; Icon__.Nmaish_.Click += Movse_Clicke;
                        Icon__.Nmaish_.BackColor = Icon_Name.BackColor = Color_1.c;
                        Di.Create_It(Iam_Name, 80, 170); Di.Set_Object_Events(Iam_Left_Name);
                        Di.Set_Object_Events(Icon_Name); Di.Set_Object_Events(Icon__.Nmaish_); Sond_P.Stream = DATA.Voise;
                        new Set_BackColor_To_Other(Iam_Name, Iam_Left_Name);
                        Create_Key_I();
                    }
                    static Bitmap Key_I;
                    void Create_Key_I()
                    {
                        if (Key_I == null)
                        {
                            Key_I = new Bitmap(Iam__.Right_.Width, Iam__.Right_.Height); Graphics G = Graphics.FromImage(Key_I); G.Clear(Color.Black);
                            int i = Key_I.Width - 2, j, y = Key_I.Height / 2, k, x = 1;
                            for (j = 0; j < Key_I.Height; j++) { Key_I.SetPixel(0, j, Color.FromArgb(0, 0, 0, 0)); }
                            while (i > 0)
                            {
                                i -= 1; k = y + i; x += 1;
                                for (j = y - i; j < k; j++)
                                { Key_I.SetPixel(x, j, Color.FromArgb(0, 0, 0, 0)); }
                            }
                        }
                    }
                    void Movse_Leave(object s, EventArgs e) { Timr__ = false; }
                    void Movse_Enter(object s, EventArgs e) { if (Timer_.Enabled == false) { Sond_P.Play(); } Timer_.Enabled = true; Timr__ = true; }
                    void Movse_Clicke(object s, EventArgs e) { if (Mouse_Clicke_.C != null) Mouse_Clicke_.C(Iam); }
                    Bitmap[] I = new Bitmap[3]; Color__ Color_1, Color_2;
                    void Create_I()
                    {
                        I[0] = new Bitmap(Iam_Left_Name.Width, Iam_Left_Name.Width); Graphics.FromImage(I[0]).Clear(Color.Black); int i, j, x, y, w, s;
                        w = I[0].Width / 3; y = I[0].Height / 2; x = I[0].Width; j = 0;
                        while (w > j)
                        {
                            j += 1; s = y + j; x -= 1;
                            if (x >= 0)
                                for (i = y - j; i < s; i++)
                                    I[0].SetPixel(x, i, Color.FromArgb(0, 0, 0, 0));
                            else j = w;
                        }
                        x = (I[0].Width * 3) / 4; j = 0;
                        while (w > j)
                        {
                            j += 1; s = y + j; x -= 1;
                            if (x >= 0)
                                for (i = y - j; i < s; i++)
                                    I[0].SetPixel(x, i, Color.Black);
                            else j = w;
                        }
                        x = (I[0].Width) / 2; j = 0;
                        while (w > j)
                        {
                            j += 1; s = y + j; x -= 1;
                            if (x >= 0)
                                for (i = y - j; i < s; i++)
                                    I[0].SetPixel(x, i, Color.FromArgb(0, 0, 0, 0));
                            else j = w;
                        }
                        x = (I[0].Width) / 4; j = 0;
                        while (w > j)
                        {
                            j += 1; s = y + j; x -= 1;
                            if (x >= 0)
                                for (i = y - j; i < s; i++)
                                    I[0].SetPixel(x, i, Color.Black);
                            else j = w;
                        }
                        I[1] = new Bitmap(I[0]); I[2] = new Bitmap(I[0]);
                        for (i = 0; i < I[1].Width; i++)
                            for (j = 0; j < I[1].Height; j++)
                            { s = I[1].GetPixel(i, j).A; if (s == 0)I[1].SetPixel(i, j, Color.FromArgb(85, 0, 0, 0)); }
                        for (i = 0; i < I[0].Width; i++)
                            for (j = 0; j < I[0].Height; j++)
                            { s = I[0].GetPixel(i, j).A; if (s == 0)I[0].SetPixel(i, j, Color.FromArgb(170, 0, 0, 0)); }
                        Iam_Left_Name.Image = I[1];
                    }
                    int i_ = 0, g = 1; bool Timr__ = false;
                    void Timer_Tik(object s, EventArgs e)
                    {
                        i_ += g; if (i_ >= I.Length) { g = -g; i_ += g; } else if (i_ <= 0) { g = -g; }
                        Iam_Left_Name.Image = I[i_];
                        if (Iam_Name.Left < (11 + Iam.Height) & Timr__ == true)
                        {
                            Iam_Name.Left += 1; int r = Iam_Name.Left - (1 + Iam.Height); Icon_Name.Left = Iam_Name.Left;
                            Icon_Name.BackColor = Color.FromArgb(Color_1.c.R + (((Color_2.c.R - Color_1.c.R) * r) / 10)
                                           , Color_1.c.G + (((Color_2.c.G - Color_1.c.G) * r) / 10), Color_1.c.B + (((Color_2.c.B - Color_1.c.B) * r) / 10));
                        }
                        else if (Timr__ == false)
                        {
                            if (Iam_Name.Left > (1 + Iam.Height))
                            {
                                Iam_Name.Left -= 1; int r = Iam_Name.Left - (1 + Iam.Height); Icon_Name.Left = Iam_Name.Left;
                                Icon_Name.BackColor = Color.FromArgb(Color_1.c.R + (((Color_2.c.R - Color_1.c.R) * r) / 10)
                                           , Color_1.c.G + (((Color_2.c.G - Color_1.c.G) * r) / 10), Color_1.c.B + (((Color_2.c.B - Color_1.c.B) * r) / 10));
                            }
                            else if (i_ == 1) Timer_.Enabled = false;
                        }
                    }
                    public void Set_Color__()
                    {
                        Icon__.Nmaish_.BackColor = Color_1.c; int r = Iam_Name.Left - (1 + Iam.Height);
                        Icon_Name.BackColor = Color.FromArgb(Color_1.c.R + (((Color_2.c.R - Color_1.c.R) * r) / 10)
                            , Color_1.c.G + (((Color_2.c.G - Color_1.c.G) * r) / 10), Color_1.c.B + (((Color_2.c.B - Color_1.c.B) * r) / 10));
                    }
                    public void Key_ON()
                    {
                        Iam__.Right_.Image = Key_I;
                        Iam__.Left_.BackColor = Iam__.Top_.BackColor = Iam__.Botom_.BackColor = Iam__.Right_.BackColor = Color.Red;
                    }
                    public void Key_OFF()
                    {
                        Iam__.Right_.Image = null;
                        Iam__.Left_.BackColor = Iam__.Top_.BackColor = Iam__.Botom_.BackColor = Iam__.Right_.BackColor = Color.Transparent;
                    }
                }
                private class Create_Icon_Txt__
                {
                    Color__ Color_1, Color_2, Name_Col; public Canges__ Mouse_Clicke_ = new Canges__(); My_Page Iam_Name, Icon_Name;
                    public void Set_Now_Name_Color(Color__ c) { Name_Col = c; Iam_Name.BackColor = Name_Col.c; }
                    public My_Page Iam, Icon_; Timer Timer_; System.Media.SoundPlayer Sond_P = new System.Media.SoundPlayer();
                    public Create_Icon_Txt__(My_Page Iam_Set, My_Page Icon_Set, Color__ Color_1_Set, Color__ Color_2_Set
                        , Color__ Name_Col_Set)
                    {
                        Iam = Iam_Set; Icon_ = Icon_Set; Color_1 = Color_1_Set; Color_2 = Color_2_Set; Name_Col = Name_Col_Set;
                        Iam_Name = new My_Page(); Icon_Name = new My_Page();
                        Iam_Name.Size = new Size(Iam.Width - 2, Iam.Height - 2); Iam_Name.Location = new Point(1, 1);
                        Icon_Name.Size = new Size(Iam.Width - 2, Iam.Height - 2); Icon_Name.Location = new Point(1, 1);
                        Iam.Controls.Add(Iam_Name); Icon_.Controls.Add(Icon_Name);
                        Timer_ = new Timer(); Timer_.Tick += Timer_Tik; Timer_.Interval = 40;
                        Iam_Name.MouseLeave += Movse_Leave; Iam_Name.MouseEnter += Movse_Enter; Iam_Name.Click += Movse_Clicke;
                        Icon_Name.MouseLeave += Movse_Leave; Icon_Name.MouseEnter += Movse_Enter; Icon_Name.Click += Movse_Clicke;
                        Icon_.MouseLeave += Movse_Leave; Icon_.MouseEnter += Movse_Enter; Icon_.Click += Movse_Clicke;
                        Icon_.BackColor = Icon_Name.BackColor = Color_1.c; Iam_Name.BackColor = Name_Col.c; Sond_P.Stream = DATA.Voise;
                    }
                    void Movse_Leave(object s, EventArgs e) { Timr__ = false; Timer_.Enabled = true; }
                    void Movse_Enter(object s, EventArgs e)
                    { if (Timer_.Enabled == false) { Sond_P.Stream = DATA.Voise; Sond_P.Play(); } Timer_.Enabled = true; Timr__ = true; }
                    void Movse_Clicke(object s, EventArgs e) { if (Mouse_Clicke_.C != null) Mouse_Clicke_.C(Iam); }
                    bool Timr__ = false;
                    void Timer_Tik(object s, EventArgs e)
                    {
                        if (Icon_Name.Width > (Iam.Width - 18) & Timr__ == true)
                        {
                            Icon_Name.Width -= 2; Icon_Name.Left += 1; int r = Iam.Width - 2 - Icon_Name.Width;
                            Icon_Name.BackColor = Color.FromArgb(Color_1.c.R + (((Color_2.c.R - Color_1.c.R) * r) / 16)
                                , Color_1.c.G + (((Color_2.c.G - Color_1.c.G) * r) / 16), Color_1.c.B + (((Color_2.c.B - Color_1.c.B) * r) / 16));
                        }
                        else if (Timr__ == false & Icon_Name.Width < (Iam.Width - 2))
                        {
                            Icon_Name.Width += 2; Icon_Name.Left -= 1; int r = Iam.Width - 2 - Icon_Name.Width;
                            Icon_Name.BackColor = Color.FromArgb(Color_1.c.R + (((Color_2.c.R - Color_1.c.R) * r) / 16)
                                , Color_1.c.G + (((Color_2.c.G - Color_1.c.G) * r) / 16), Color_1.c.B + (((Color_2.c.B - Color_1.c.B) * r) / 16));
                        }
                        else Timer_.Enabled = false;
                        if (Iam_Name.Image != null) Iam_Name.Width = (Iam_Name.Image.Width * Icon_Name.Width) / (Iam.Width - 2);
                        Iam_Name.Left = (Iam.Width / 2) - (Iam_Name.Width / 2);
                    }
                    public void Set_Name_(Bitmap Name_Set)
                    {
                        Iam_Name.Image = Name_Set;
                        if (Iam_Name.Image != null)
                        { Iam_Name.Width = (Iam_Name.Image.Width * Icon_Name.Width) / (Iam.Width - 2); Iam_Name.Height = Name_Set.Height; }
                        else { Iam_Name.Size = Icon_Name.Size; }
                        Iam_Name.Location = new Point((Iam.Width / 2) - (Iam_Name.Width / 2), (Iam.Height / 2) - (Iam_Name.Height / 2));
                    }
                    public void Set_Color__()
                    {
                        Icon_.BackColor = Color_1.c; Iam_Name.BackColor = Name_Col.c; int r = Iam.Width - 2 - Icon_Name.Width;
                        Icon_Name.BackColor = Color.FromArgb(Color_1.c.R + (((Color_2.c.R - Color_1.c.R) * r) / 16)
                            , Color_1.c.G + (((Color_2.c.G - Color_1.c.G) * r) / 16), Color_1.c.B + (((Color_2.c.B - Color_1.c.B) * r) / 16));
                    }
                }
                private class Create_Icon_Close_ : Create_Icon_Cover
                {
                    public Canges__ Mouse_Clicke_ = new Canges__(); System.Media.SoundPlayer Sond_P = new System.Media.SoundPlayer();
                    Base_Dinamic_Color Di = new Base_Dinamic_Color();
                    public Create_Icon_Close_(My_Page Iam_Set, My_Page Icon_Set, My_Page Back_Set, Color__ Color_Back_Set)
                    {
                        Iam = Iam_Set; Icon_ = Icon_Set; Back_ = Back_Set; Color_Back = Color_Back_Set;
                        Create_Cover(); Iam__.Nmaish_.Click += Movse_Clicke; Back__.Nmaish_.Click += Movse_Clicke;
                        Iam__.Top_.Height = Iam__.Botom_.Height = Iam__.Left_.Width = Iam__.Right_.Width
                            = Icon__.Top_.Height = Icon__.Botom_.Height = Icon__.Left_.Width = Icon__.Right_.Width
                            = Back__.Top_.Height = Back__.Botom_.Height = Back__.Left_.Width = Back__.Right_.Width = 7;
                        Back__.Nmaish_.BackColor = Color_Back.c; Create_I();
                        Di.Create_It(Iam__.Nmaish_, 100, 150); Di.Set_Object_Events(Back__.Nmaish_);
                        Sond_P.Stream = DATA.Voise; Iam__.Nmaish_.MouseEnter += Movse_Enter; Back__.Nmaish_.MouseEnter += Movse_Enter;
                        Iam.SizeChanged += Iam_SizeChanged;
                    }
                    void Iam_SizeChanged(object s, EventArgs e) { Back__.Nmaish_.BackColor = Color_Back.c; Create_I(); }
                    Bitmap I;
                    void Create_I()
                    {
                        I = new Bitmap(Iam__.Nmaish_.Height, Iam__.Nmaish_.Height); Graphics.FromImage(I).Clear(Color.Black);
                        int i, j, k, s, l; l = I.Width / 5;
                        for (i = 0; i < I.Height; i++)
                        {
                            k = ((i + l) < I.Height) ? (i + l) : (I.Height - 1);
                            s = 127 + (int)(128 * Math.Sin((i * 3.1415) / I.Height));
                            for (j = ((i - l) > 0) ? (i - l) : 0; j <= k; j++)
                            { I.SetPixel(j, i, Color.FromArgb(255 - s, 0, 0, 0)); I.SetPixel(I.Width - 1 - j, i, I.GetPixel(j, i)); }
                        }
                        Iam__.Nmaish_.Image = I;
                    }
                    void Movse_Enter(object s, EventArgs e) { Sond_P.Play(); }
                    void Movse_Clicke(object s, EventArgs e) { if (Mouse_Clicke_.C != null) Mouse_Clicke_.C(Iam); }
                    public void Set_Color__() { Back__.Nmaish_.BackColor = Color_Back.c; }
                }
                private class Create_Icon_For_Color_
                {
                    My_Page Iam, Icon_; My_Page HS_1, HS_2, HS_3, HS_1_Back, HS_2_Back, HS_3_Back; Base_HScrollBar HS_R, HS_G, HS_B;
                    public Canges__ Iam_Event = new Canges__(); Base_BackColor HS_1_BackColor = new Base_BackColor(); Color__ Color__;
                    public Create_Icon_For_Color_(My_Page Iam_Set, My_Page Icon_Set, Color__ Color_Control_Set, Color__ Color_1_Set
                        , Color__ Color_2_Set)
                    {
                        Iam = Iam_Set; Icon_ = Icon_Set; Color__ = Color_Control_Set;
                        HS_1 = new My_Page(); HS_2 = new My_Page(); HS_3 = new My_Page();
                        HS_1_Back = new My_Page(); HS_2_Back = new My_Page(); HS_3_Back = new My_Page();
                        Iam.Controls.Add(HS_1); Iam.Controls.Add(HS_2); Iam.Controls.Add(HS_3);
                        Icon_.Controls.Add(HS_1_Back); Icon_.Controls.Add(HS_2_Back); Icon_.Controls.Add(HS_3_Back);
                        HS_1.Size = HS_2.Size = HS_3.Size = new Size(Iam.Width, Iam.Height / 3);
                        HS_1_Back.Size = HS_2_Back.Size = HS_3_Back.Size = new Size(Iam.Width, Iam.Height / 3);
                        HS_3.Dock = DockStyle.Bottom; HS_2.Dock = DockStyle.Bottom; HS_1.Dock = DockStyle.Fill;
                        HS_3_Back.Dock = DockStyle.Bottom; HS_2_Back.Dock = DockStyle.Bottom; HS_1_Back.Dock = DockStyle.Fill;
                        HS_R = new Base_HScrollBar(); HS_R.Create_It(HS_1, true, null, HS_1_Back);
                        HS_G = new Base_HScrollBar(); HS_G.Create_It(HS_2, true, null, HS_2_Back);
                        HS_B = new Base_HScrollBar(); HS_B.Create_It(HS_3, true, null, HS_3_Back);
                        HS_R.Event_Sent.C += HS__Event_C; HS_G.Event_Sent.C += HS__Event_C; HS_B.Event_Sent.C += HS__Event_C;
                        HS_1_BackColor.Create_It(HS_1_Back, Color_1_Set, Color_2_Set, null, null);
                        HS_1_BackColor.Set_Object_Events(HS_2_Back); HS_1_BackColor.Set_Object_Events(HS_3_Back);
                        HS_1_BackColor.Set_Object_Events(HS_1); HS_1_BackColor.Set_Object_Events(HS_2); HS_1_BackColor.Set_Object_Events(HS_3);
                        new Set_BackColor_To_Other(HS_1_Back, HS_2_Back); new Set_BackColor_To_Other(HS_1_Back, HS_3_Back);
                        Base_Color_to_Color C_To_C_1 = new Base_Color_to_Color(), C_To_C_2 = new Base_Color_to_Color()
                            , C_To_C_3 = new Base_Color_to_Color();
                        Color__ CR1 = new Color__(), CR2 = new Color__(), CG1 = new Color__(), CG2 = new Color__()
                            , CB1 = new Color__(), CB2 = new Color__();
                        CR1.c = Color.FromArgb(128, 0, 0); CR2.c = Color.FromArgb(255, 0, 0);
                        CG1.c = Color.FromArgb(0, 128, 0); CG2.c = Color.FromArgb(0, 255, 0);
                        CB1.c = Color.FromArgb(0, 0, 128); CB2.c = Color.FromArgb(0, 0, 255);
                        C_To_C_1.Create_It(HS_1, CR1, CR2); C_To_C_2.Create_It(HS_2, CG1, CG2); C_To_C_3.Create_It(HS_3, CB1, CB2);
                        C_To_C_1.Set_Object_Events(HS_1_Back); C_To_C_2.Set_Object_Events(HS_2_Back); C_To_C_3.Set_Object_Events(HS_3_Back);
                        bool R = false, G = false, B = false;
                        if (Color__.c.R < 5) R = true; if (Color__.c.G < 5) G = true; if (Color__.c.B < 5) B = true;
                        if (R == true | G == true | B == true)
                        { Color__.c = Color.FromArgb((R == false) ? Color__.c.R : 5, (G == false) ? Color__.c.G : 5, (B == false) ? Color__.c.B : 5); }
                        Set_Color_To_Disp();
                    }
                    double Taqsim(double a, double b) { return (a / b); }
                    public void Set_Color_To_Disp()
                    {
                        HS_R.Vlume_Double = Taqsim(Color__.c.R - 5, 255); HS_G.Vlume_Double = Taqsim(Color__.c.G - 5, 255);
                        HS_B.Vlume_Double = Taqsim(Color__.c.B - 5, 255);
                    }
                    void Set_Disp_To_Color() { Color__.c = Color.FromArgb(HS_R.Get(5, 255), HS_G.Get(5, 255), HS_B.Get(5, 255)); }
                    void HS__Event_C(My_Page Se) { Set_Disp_To_Color(); if (Iam_Event.C != null) Iam_Event.C(Iam); }
                    public void Set_Color__() { HS_1_BackColor.Color_Set(); }
                }
                private class Create_HScrollBar
                {
                    My_Page Iam, Icon_, Back_; public My_Page Left_, Right_, HS_; My_Page Left_Back, Right_Back, HS_Back;
                    public Base_HScrollBar HS___; public Base_Icon_T_B_L_R Left___, Right___; bool__ Enable__ = new bool__();
                    Base_BackColor HS_BackColor = new Base_BackColor(), Left_BackColor = new Base_BackColor(), Right_BackColor = new Base_BackColor();
                    public Create_HScrollBar(My_Page Iam_Set, My_Page Icon_Set, My_Page Back_Set, Color__ Color_1_Set, Color__ Color_2_Set)
                    {
                        Iam = Iam_Set; Icon_ = Icon_Set; Back_ = Back_Set; HS_ = new My_Page(); HS_Back = new My_Page();
                        Iam.MinimumSize = new Size(10, 10);
                        Left_ = new My_Page(); Right_ = new My_Page(); Left_Back = new My_Page(); Right_Back = new My_Page();
                        Iam.Controls.Add(HS_); Iam.Controls.Add(Left_); Iam.Controls.Add(Right_);
                        Icon_.Controls.Add(HS_Back); Icon_.Controls.Add(Left_Back); Icon_.Controls.Add(Right_Back);
                        HS_.Dock = DockStyle.Fill;
                        if (Iam.Dock == DockStyle.Bottom) { Left_.Dock = DockStyle.Left; Right_.Dock = DockStyle.Right; }
                        else { Left_.Dock = DockStyle.Top; Right_.Dock = DockStyle.Top; }
                        HS_Back.Dock = DockStyle.Fill;
                        HS___ = new Base_HScrollBar(); Enable__.b = true;
                        if (Iam.Dock == DockStyle.Bottom)
                        {
                            Left_.Dock = DockStyle.Left; Right_.Dock = DockStyle.Right; Right_.Width = Left_.Width = Iam.Height / 2;
                            Left_Back.Dock = DockStyle.Left; Right_Back.Dock = DockStyle.Right; Right_Back.Width = Left_Back.Width = Iam.Height / 2;
                            HS___.Create_It(HS_, true, Enable__, HS_Back);
                        }
                        else
                        {
                            Left_.Dock = DockStyle.Top; Right_.Dock = DockStyle.Bottom; Right_.Height = Left_.Height = Iam.Width / 2;
                            Left_Back.Dock = DockStyle.Top; Right_Back.Dock = DockStyle.Bottom; Right_Back.Height = Left_Back.Height = Iam.Width / 2;
                            HS___.Create_It(HS_, false, Enable__, HS_Back);
                        }
                        Left___ = new Base_Icon_T_B_L_R(); Left___.My_Create_It(Left_, Left_Back);
                        Right___ = new Base_Icon_T_B_L_R(); Right___.My_Create_It(Right_, Right_Back);
                        Right_BackColor.Create_It(Right_Back, Color_1_Set, Color_2_Set, Color_1_Set, Enable__); Right_BackColor.Set_Object_Events(Right_);
                        Left_BackColor.Create_It(Left_Back, Color_1_Set, Color_2_Set, Color_1_Set, Enable__); Left_BackColor.Set_Object_Events(Left_);
                        HS_BackColor.Create_It(HS_Back, Color_1_Set, Color_2_Set, Color_1_Set, Enable__); HS_BackColor.Set_Object_Events(HS_);
                        Back_.SizeChanged += Iam_Dock_Size_Canghe; Back_.DockChanged += Iam_Dock_Size_Canghe;
                    }
                    void Iam_Dock_Size_Canghe(object s, EventArgs e)
                    {
                        if (Back_.Dock == DockStyle.Bottom)
                        {
                            Iam.Dock = Icon_.Dock = Back_.Dock; Iam.Height = Icon_.Height = Back_.Height;
                            Left_.Dock = DockStyle.Left; Right_.Dock = DockStyle.Right; Right_.Width = Left_.Width = Iam.Height / 2;
                            Left_Back.Dock = DockStyle.Left; Right_Back.Dock = DockStyle.Right; Right_Back.Width = Left_Back.Width = Iam.Height / 2;
                            HS___.WE__ = true;
                        }
                        else
                        {
                            Iam.Dock = Icon_.Dock = Back_.Dock; Iam.Width = Icon_.Width = Back_.Width;
                            Left_.Dock = DockStyle.Top; Right_.Dock = DockStyle.Bottom; Right_.Height = Left_.Height = Iam.Width / 2;
                            Left_Back.Dock = DockStyle.Top; Right_Back.Dock = DockStyle.Bottom; Right_Back.Height = Left_Back.Height = Iam.Width / 2;
                            HS___.WE__ = false;
                        }
                    }
                    public void Enable_Set(bool V) { Enable__.b = V; Set_Color__(); }
                    public void Set_Color__() { Right_BackColor.Color_Set(); Left_BackColor.Color_Set(); HS_BackColor.Color_Set(); }
                }
                private class Create_Name_Panel
                {
                    public My_Page Iam, Clos_, Nmaish_, Name_, Left_, Right_; public Even__ Evant_Set_Nam = new Even__();
                    public Create_Name_Panel(My_Page Iam_set, bool Name_Dock_Fill, bool Right_Left)
                    {
                        Iam = Iam_set; Clos_ = new My_Page(); Nmaish_ = new My_Page();
                        Iam.Controls.Add(Nmaish_); Iam.Controls.Add(Clos_); Nmaish_.Dock = DockStyle.Fill;
                        Clos_.Dock = DockStyle.Right; Clos_.Width = Iam.Height;
                        if (Name_Dock_Fill == false)
                        {
                            Name_ = new My_Page(); Nmaish_.Controls.Add(Name_); Name_.Size = new Size(Iam.Height, Iam.Height);
                            Name_.Location = new Point(((Iam.Width - Iam.Height) / 2) - (Name_.Width / 2), 0);
                            if (Right_Left == true)
                            {
                                Left_ = new My_Page(); Right_ = new My_Page(); Name_.Controls.Add(Left_); Name_.Controls.Add(Right_);
                                Left_.Dock = DockStyle.Left; Right_.Dock = DockStyle.Right;
                                Left_.Width = Right_.Width = Iam.Height / 2; Name_.SizeMode = PictureBoxSizeMode.Zoom;
                            }
                        }
                    }
                    public void Set_Events() { Iam.SizeChanged += Iam_Resize; }
                    void Iam_Resize(object s, EventArgs e)
                    {
                        Siz S = (Name_.Image != null) ? new Siz((Name_.Image.Width * Iam.Height) / Name_.Image.Height, Iam.Height) : null;
                        Set_Size_Now(S);
                    }
                    public void Set_Size_Now(Siz I)
                    {
                        Clos_.Width = Iam.Height;
                        if (I != null)
                        {
                            Size S;
                            if (Left_ != null)
                            {
                                S = new Size((
                                    (
                                       (((Iam.Height * I.Width) / I.Height) + Iam.Height) > (I.Width + I.Height)) ?
                                                     (I.Width + I.Height) : (((Iam.Height * I.Width) / I.Height) + Iam.Height)) - 1
                                     , ((Iam.Height > I.Height) ? I.Height : Iam.Height));
                                if (S.Width > (Iam.Width - Iam.Height))
                                { Name_.Size = new Size(Iam.Width - Iam.Height, (((Iam.Width - Iam.Height) * S.Height) / S.Width)); }
                                else Name_.Size = S;
                                Left_.Width = Right_.Width = S.Height / 2;
                            }
                            else
                            {
                                S = new Size((((Iam.Height * I.Width) / I.Height) > I.Width) ? I.Width : ((Iam.Height * I.Width) / I.Height)
                                    , (Iam.Height > I.Height) ? I.Height : Iam.Height);
                                if (S.Width > (Iam.Width - Iam.Height))
                                { Name_.Size = new Size(Iam.Width - Iam.Height, (((Iam.Width - Iam.Height) * S.Height) / S.Width)); }
                                else Name_.Size = S;
                            }
                            Name_.Location =
                                new Point(((Iam.Width - Iam.Height) / 2) - (Name_.Width / 2), (Iam.Height / 2) - (Name_.Height / 2));
                        }
                        else
                        {
                            Name_.Size = new Size(Iam.Height, Iam.Height);
                            if (Left_ != null) { Left_.Width = Right_.Width = Iam.Height / 2; }
                            Name_.Location = new Point(((Iam.Width - Iam.Height) / 2) - (Name_.Width / 2), (Iam.Height / 2) - (Name_.Height / 2));
                        }
                    }
                }
                //---------------------------------------------------------------// Control s Create
                private class Control_Cover_Base
                {
                    public My_Page Iam_, Top_, Left_, Right_, Botom_, Bain_1, Name_, Bain_2, Control__, Nmaish_; public Create_Name_Panel Name_P;
                    public Control_Cover_Base(char Control_Set)
                    {
                        Iam_ = new My_Page(); Iam_.Location = new Point(0, 0);
                        Top_ = new My_Page(); Botom_ = new My_Page(); Left_ = new My_Page(); Right_ = new My_Page();
                        Bain_1 = new My_Page(); Name_ = new My_Page(); Nmaish_ = new My_Page();
                        Iam_.Controls.Add(Nmaish_);
                        if (Control_Set == 'B' | Control_Set == 'R')
                        {
                            Bain_2 = new My_Page(); Control__ = new My_Page();
                            Iam_.Controls.Add(Bain_2); Iam_.Controls.Add(Control__);
                            if (Control_Set == 'B') { Bain_2.Dock = DockStyle.Bottom; Control__.Dock = DockStyle.Bottom; Bain_2.Height = 1; }
                            else { Bain_2.Dock = DockStyle.Right; Control__.Dock = DockStyle.Right; Bain_2.Width = 1; }
                        }
                        Iam_.Controls.Add(Bain_1); Iam_.Controls.Add(Name_); Iam_.Controls.Add(Left_); Iam_.Controls.Add(Right_);
                        Iam_.Controls.Add(Botom_); Iam_.Controls.Add(Top_);
                        Top_.Height = Botom_.Height = Left_.Width = Right_.Width = Bain_1.Height = 1;
                        Top_.Dock = DockStyle.Top; Botom_.Dock = DockStyle.Bottom; Left_.Dock = DockStyle.Left; Right_.Dock = DockStyle.Right;
                        Name_.Dock = DockStyle.Top; Bain_1.Dock = DockStyle.Top; Nmaish_.Dock = DockStyle.Fill;
                    }
                }
                private class Control_Cover
                {
                    public Details_Controls I_Details; public My_Page Iam_Panel, Icon_Panel, Back_Panel;
                    public Color__ Col_Back, col_1, col_2, col_Top, Name_col; public Control_Cover_Base Iam, Icon_, Back_;
                    public Create_Icon_Close_ Icon_Clos; public Create_HScrollBar HS_P;
                    public Base_Icon_T_B_L_R L_, R_; public bool__ Enable_L, Enable_R;
                    public Base_BackColor LName_B_color, RName_B_color; Base_Mouse_Move_For_Obj Move_Page_1, Move_Page_2, Move_Page_3;
                    public void Create_Cover(bool Name_R_L)
                    {
                        Iam = new Control_Cover_Base(I_Details.Control_Botom_Or_Left);
                        Icon_ = new Control_Cover_Base(I_Details.Control_Botom_Or_Left);
                        Back_ = new Control_Cover_Base(I_Details.Control_Botom_Or_Left);
                        Iam_Panel.Controls.Add(Iam.Iam_); Icon_Panel.Controls.Add(Icon_.Iam_); Back_Panel.Controls.Add(Back_.Iam_);
                        new Set_Siz_Loc_To_Other(Iam.Iam_, Iam_Panel).Remve_Loc_Set(); Set_Detail_to_Object();
                        Iam.Name_P = new Create_Name_Panel(Iam.Name_, false, Name_R_L);
                        Icon_.Name_P = new Create_Name_Panel(Icon_.Name_, false, Name_R_L);
                        if (Name_R_L == true) { Enable_L = new bool__(); Enable_R = new bool__(); }
                        Back_.Name_P = new Create_Name_Panel(Back_.Name_, true, false); Iam.Name_P.Name_.BackColor = Name_col.c;
                        Icon_Clos = new Create_Icon_Close_(Iam.Name_P.Clos_, Icon_.Name_P.Clos_, Back_.Name_P.Clos_, Col_Back);
                        new Set_Siz_Loc_To_Other(Iam.Iam_, Icon_.Iam_); new Set_Siz_Loc_To_Other(Icon_.Iam_, Back_.Iam_);
                        new Set_Siz_Loc_To_Other(Iam.Name_, Icon_.Name_); new Set_Siz_Loc_To_Other(Icon_.Name_, Back_.Name_);
                        new Set_Siz_Loc_To_Other(Iam_Panel, Icon_Panel); new Set_Siz_Loc_To_Other(Icon_Panel, Back_Panel);
                        new Set_Siz_Loc_To_Other(Iam.Name_P.Name_, Icon_.Name_P.Name_); Iam.Name_P.Set_Events();
                        Icon_.Name_P.Nmaish_.BackColor = Icon_.Name_P.Name_.BackColor = col_Top.c;
                        Icon_.Nmaish_.BackColor = col_1.c;
                        if (Iam.Name_P.Left_ != null)
                        {
                            L_ = new Base_Icon_T_B_L_R(); L_.My_Create_It(Iam.Name_P.Left_, Icon_.Name_P.Left_);
                            R_ = new Base_Icon_T_B_L_R(); R_.My_Create_It(Iam.Name_P.Right_, Icon_.Name_P.Right_);
                            LName_B_color = new Base_BackColor(); LName_B_color.Create_It(Icon_.Name_P.Left_, col_Top, col_2, col_Top, Enable_L);
                            RName_B_color = new Base_BackColor(); RName_B_color.Create_It(Icon_.Name_P.Right_, col_Top, col_2, col_Top, Enable_R);
                            LName_B_color.Set_Object_Events(Iam.Name_P.Left_); RName_B_color.Set_Object_Events(Iam.Name_P.Right_);
                            new Set_BackColor_To_Other(Iam.Name_P.Name_, Iam.Name_P.Left_);
                            new Set_BackColor_To_Other(Iam.Name_P.Name_, Iam.Name_P.Right_);
                            Icon_.Name_P.Left_.BackColor = Icon_.Name_P.Right_.BackColor = col_Top.c;
                            new Set_Siz_Loc_To_Other(Iam.Name_P.Left_, Icon_.Name_P.Left_);
                            new Set_Siz_Loc_To_Other(Iam.Name_P.Right_, Icon_.Name_P.Right_);
                        }
                        if (Iam.Control__ != null)
                        {
                            new Set_Siz_Loc_To_Other(Iam.Control__, Icon_.Control__); new Set_Siz_Loc_To_Other(Icon_.Control__, Back_.Control__);
                            HS_P = new Create_HScrollBar(Iam.Control__, Icon_.Control__, Back_.Control__, col_1, col_2);
                            new Set_BackColor_To_Other(Iam.Name_P.Name_, HS_P.HS_); new Set_BackColor_To_Other(Iam.Name_P.Name_, HS_P.Left_);
                            new Set_BackColor_To_Other(Iam.Name_P.Name_, HS_P.Right_); Back_.Bain_2.BackColor = Col_Back.c;
                            Back_.Control__.SizeChanged += Iam_Control_SizeChanged; Back_.Control__.DockChanged += Iam_Control_SizeChanged;
                        }
                        Back_.Top_.BackColor = Back_.Botom_.BackColor = Back_.Left_.BackColor = Back_.Right_.BackColor = Back_.Bain_1.BackColor
                            = Col_Back.c;
                        Move_Page_1 = new Base_Mouse_Move_For_Obj(Icon_.Name_P.Nmaish_, Cursors.SizeAll);
                        Move_Page_2 = new Base_Mouse_Move_For_Obj(Icon_.Name_P.Name_, Cursors.SizeAll);
                        Move_Page_3 = new Base_Mouse_Move_For_Obj(Iam.Name_P.Name_, Cursors.SizeAll);
                        Move_Page_1.Mouse_Move_Event += Move_Page_Event_1; Move_Page_2.Mouse_Move_Event += Move_Page_Event_2;
                        Move_Page_3.Mouse_Move_Event += Move_Page_Event_3;
                    }
                    void Move_Page_Event_1(My_Page s) { Move_Page_T_(Move_Page_1.Get_W(), Move_Page_1.Get_H()); }
                    void Move_Page_Event_2(My_Page s) { Move_Page_T_(Move_Page_2.Get_W(), Move_Page_2.Get_H()); }
                    void Move_Page_Event_3(My_Page s) { Move_Page_T_(Move_Page_3.Get_W(), Move_Page_3.Get_H()); }
                    void Move_Page_T_(int x, int y) { Iam_Panel.Left += x; Iam_Panel.Top += y; Set_Object_to_Detail(); }
                    public void Set_Name_()
                    {
                        if (Iam.Name_P.Evant_Set_Nam.C != null)
                        {
                            if (Iam.Name_P.Name_.Height > 255) Iam.Name_P.Name_.Height = 255;
                            else if (Iam.Name_P.Name_.Height < 15) Iam.Name_P.Name_.Height = 15;
                            Iam.Name_P.Evant_Set_Nam.C(Iam.Name_P.Name_, true);
                            Iam.Name_P.Set_Size_Now(new Siz(Iam.Name_P.Name_.Image.Width, Iam.Name_P.Name_.Image.Height));
                        }
                    }
                    public void Set_Color()
                    {
                        if (Iam.Name_P.Left_ != null) { LName_B_color.Color_Set(); RName_B_color.Color_Set(); } Icon_Clos.Set_Color();
                        Icon_Clos.Set_Color__(); Icon_.Nmaish_.BackColor = col_1.c;
                        Icon_.Name_P.Nmaish_.BackColor = Icon_.Name_P.Name_.BackColor = col_Top.c;
                        Iam.Name_P.Name_.BackColor = Name_col.c; if (Iam.Control__ != null) { Back_.Bain_2.BackColor = Col_Back.c; HS_P.Set_Color__(); }
                        Back_.Top_.BackColor = Back_.Botom_.BackColor = Back_.Left_.BackColor = Back_.Right_.BackColor = Back_.Bain_1.BackColor
                            = Col_Back.c;
                    }
                    public char Get_Control_Botom_or_Right()
                    { if (Iam.Control__ != null) { if (Iam.Control__.Dock == DockStyle.Bottom)return 'B'; else return 'R'; } else return 'N'; }
                    public void Set_Control_Botom_or_Right(char Value)
                    {
                        if (Iam.Control__ != null)
                        {
                            I_Details.Control_Botom_Or_Left = Value;
                            if (I_Details.Control_Botom_Or_Left == 'B')
                            {
                                int i = ((I_Details.Control_W * 3) + 2); if (Iam.Iam_.Width < i) Iam.Iam_.Width = i;
                                Back_.Control__.Dock = DockStyle.Bottom; Back_.Control__.Height = I_Details.Control_W;
                            }
                            else if (I_Details.Control_Botom_Or_Left == 'R')
                            {
                                int i = (I_Details.Control_W * 3) + 3 + Iam.Name_.Height; if (Iam.Iam_.Height < i) Iam.Iam_.Height = i;
                                Back_.Control__.Dock = DockStyle.Right; Back_.Control__.Width = I_Details.Control_W;
                            }
                        }
                        else I_Details.Control_Botom_Or_Left = 'N';
                    }
                    void Iam_Control_SizeChanged(object s, EventArgs e)
                    {
                        if (Back_.Control__.Dock == DockStyle.Bottom)
                        {
                            Iam.Bain_2.Dock = Icon_.Bain_2.Dock = Back_.Bain_2.Dock = DockStyle.Bottom;
                            Iam.Bain_2.Height = Icon_.Bain_2.Height = Back_.Bain_2.Height = 1;
                        }
                        else
                        {
                            Iam.Bain_2.Dock = Icon_.Bain_2.Dock = Back_.Bain_2.Dock = DockStyle.Right;
                            Iam.Bain_2.Width = Icon_.Bain_2.Width = Back_.Bain_2.Width = 1;
                        }
                    }
                    void Set_Detail_to_Object()
                    {
                        Set_Control_Botom_or_Right(I_Details.Control_Botom_Or_Left);

                        if (I_Details.Control_Botom_Or_Left == 'B') Iam.Control__.Height = I_Details.Control_W;
                        else if (I_Details.Control_Botom_Or_Left == 'R') Iam.Control__.Width = I_Details.Control_W;
                        Iam.Name_.Height = I_Details.Name_H;
                        Iam_Panel.Location = new Point(I_Details.This_Point.X, I_Details.This_Point.Y);
                        Iam.Iam_.Size = new Size(I_Details.This_Size.Width, I_Details.This_Size.Height);
                        Iam_Panel.Size = new Size(I_Details.This_Size.Width, I_Details.This_Size.Height);
                        Set_Object_to_Detail();
                    }
                    public void Set_Object_to_Detail()
                    {
                        I_Details.Control_Botom_Or_Left = Get_Control_Botom_or_Right();
                        if (I_Details.Control_Botom_Or_Left == 'B') I_Details.Control_W = Iam.Control__.Height;
                        else if (I_Details.Control_Botom_Or_Left == 'R') I_Details.Control_W = Iam.Control__.Width;
                        else I_Details.Control_W = 1;
                        I_Details.Name_H = Iam.Name_.Height;
                        I_Details.This_Point = new Point(Iam_Panel.Left, Iam_Panel.Top);
                        I_Details.This_Size = new Size(Iam.Iam_.Width, Iam.Iam_.Height);
                    }
                    public int Max_Control_W()
                    {
                        int i = (Iam.Control__.Dock == DockStyle.Bottom) ? (Iam.Control__.Width / 3) : (Iam.Control__.Height / 3), j;
                        if (Iam.Control__.Dock == DockStyle.Bottom) j = Iam.Iam_.Height - Iam.Name_.Height - 5;
                        else j = Iam.Iam_.Width - 4;
                        return (i > j) ? j : i;
                    }
                    public int Max_Name_H()
                    {
                        int i = Iam.Iam_.Height - 5, j = Iam.Name_.Width / 3;
                        if (Iam.Control__ != null)
                            if (Get_Control_Botom_or_Right() == 'B') { i -= (Iam.Control__.Height + 1); }
                            else { i -= ((Iam.Control__.Width * 3) + 1); }
                        return (i > j) ? j : i;
                    }
                    public int Min_Iam_W()
                    {
                        int i = Iam.Name_.Height * 3, j = 0;
                        if (Iam.Control__ != null)
                            if (Iam.Control__.Dock == DockStyle.Bottom) j = Iam.Control__.Height * 3;
                            else j = Iam.Control__.Width + 1 + 1;
                        return (((i > j) ? i : j) + 2);
                    }
                    public int Min_Iam_H()
                    {
                        int i = Iam.Name_.Height + 3;
                        if (Iam.Control__ != null)
                            if (Iam.Control__.Dock == DockStyle.Bottom) i += (Iam.Control__.Height + 1 + 1);
                            else i += (Iam.Control__.Width * 3);
                        return i;
                    }
                }
                private class Control_Control : Control_Cover
                {
                    Base_Mouse_Move_For_Obj Top_Back, Botom_Back, Left_Back, Right_Back, Bain_1_Back, Bain_2_Back;
                    public Color__ Txt_col, Txt_Up_Col; Bitmap[] Pag_I = new Bitmap[7]; My_Page[] Pag_ = new My_Page[7];
                    public Canges__ Evant_Get_Image = new Canges__(), Evant_Eqval = new Canges__();
                    public void Create_It(My_Page Iam_Set, My_Page Icon_Set, My_Page Back_Set, Details_Controls Details_Set
                        , Bitmap[] Pag_Image_7_Set, bool[] Set_Image_Set, Color__ Color_Back_Set, Color__ Color_1_set, Color__ Color_2_set
                        , Color__ Color_Top_Set, Color__ Name_Color_set, Color__ Txt_Color_set, Color__ Txt_Up_Color_set, int__ Value_n_Set
                        , int__ Value_Max_Set, int__ Value_Min_Set)
                    {
                        Iam_Panel = Iam_Set; Icon_Panel = Icon_Set; Back_Panel = Back_Set; I_Details = Details_Set; Pag_I = Pag_Image_7_Set;
                        col_1 = Color_1_set; col_2 = Color_2_set; col_Top = Color_Top_Set; Name_col = Name_Color_set; Txt_col = Txt_Color_set;
                        Txt_Up_Col = Txt_Up_Color_set;
                        if (I_Details.Control_Botom_Or_Left != 'B' & I_Details.Control_Botom_Or_Left != 'R') I_Details.Control_Botom_Or_Left = 'B';
                        Col_Back = Color_Back_Set; Create_Cover(false); Set_Image = Set_Image_Set;
                        Top_Back = new Base_Mouse_Move_For_Obj(Back_.Top_, Cursors.SizeNS);
                        Botom_Back = new Base_Mouse_Move_For_Obj(Back_.Botom_, Cursors.SizeNS);
                        Left_Back = new Base_Mouse_Move_For_Obj(Back_.Left_, Cursors.SizeWE);
                        Right_Back = new Base_Mouse_Move_For_Obj(Back_.Right_, Cursors.SizeWE);
                        Top_Back.Mouse_Move_Event += Top_Mouse_Move; Top_Back.Mouse_Up_Event += Mouse_S_Up;
                        Botom_Back.Mouse_Move_Event += Botom_Mouse_Move; Botom_Back.Mouse_Up_Event += Mouse_S_Up;
                        Left_Back.Mouse_Move_Event += Left_Mouse_Move; Left_Back.Mouse_Up_Event += Mouse_Up_s_By_Set_Name;
                        Right_Back.Mouse_Move_Event += Right_Mouse_Move; Right_Back.Mouse_Up_Event += Mouse_Up_s_By_Set_Name;
                        Bain_1_Back = new Base_Mouse_Move_For_Obj(Back_.Bain_1, Cursors.SizeNS);
                        Icon_.Name_P.Nmaish_.DoubleClick += Iam_Name_DoubleClick; Icon_.Name_P.Name_.DoubleClick += Iam_Name_DoubleClick;
                        Iam.Name_P.Name_.DoubleClick += Iam_Name_DoubleClick;
                        if (Back_.Bain_2.Dock == DockStyle.Bottom) Bain_2_Back = new Base_Mouse_Move_For_Obj(Back_.Bain_2, Cursors.SizeNS);
                        else Bain_2_Back = new Base_Mouse_Move_For_Obj(Back_.Bain_2, Cursors.SizeWE);
                        Back_.Bain_2.DockChanged += Back__Bain_2_DockChanged;
                        Iam.Nmaish_.SizeChanged += Iam_Nmaish__; Iam.Control__.DockChanged += Iam_Nmaish__;
                        Bain_1_Back.Mouse_Move_Event += Bain_1_Back_Mouse_Move; Bain_1_Back.Mouse_Up_Event += Mouse_Up_s_By_Set_Name;
                        Bain_2_Back.Mouse_Move_Event += Bain_2_Back_Mouse_Move; Bain_2_Back.Mouse_Up_Event += Mouse_S_Up;
                        int i; for (i = 0; i < Pag_.Length; i++) { Pag_[i] = new My_Page(); }
                        Iam.Nmaish_.Controls.Add(Pag_[2]); Iam.Nmaish_.Controls.Add(Pag_[1]); Iam.Nmaish_.Controls.Add(Pag_[3]);
                        Iam.Nmaish_.Controls.Add(Pag_[0]); Iam.Nmaish_.Controls.Add(Pag_[4]); Iam.Nmaish_.Controls.Add(Pag_[5]);
                        if (Pag_I.Length > 6) { Iam.Nmaish_.Controls.Add(Pag_[6]); }
                        Timer_ = new Timer(); Timer_.Interval = 40; Timer_.Tick += Timer_Tick; Timer_.Enabled = false;
                        Value_Timer_n = new int__();
                        Value_Max = Value_Max_Set; Value_n = Value_n_Set; Value_Min = Value_Min_Set; Value_Timer_n.i = Value_n.i * 6;
                        HS_P.Left___.My_Click.C += HS_P_Left__My_Click; HS_P.Right___.My_Click.C += HS_P_Right__My_Click;
                        HS_P.HS___.Event_Sent.C += HS_P_HS_Event_Sent;
                        HS_P.HS___.Vlume_Double = Taqsim__(Value_n.i - Value_Min.i, Value_Max.i - Value_Min.i);
                    }
                    double Taqsim__(double a, double b) { return a / b; }
                    void HS_P_Left__My_Click(My_Page s)
                    {
                        if (Value_n.i > Value_Min.i)
                        {
                            Value_n.i -= 1; HS_P.HS___.Vlume_Double = Taqsim__(Value_n.i - Value_Min.i, Value_Max.i - Value_Min.i);
                            if (Evant_Cange_Value.C != null) Evant_Cange_Value.C(Iam.Iam_); Timer_.Enabled = true;
                        }
                    }
                    void HS_P_Right__My_Click(My_Page s)
                    {
                        if (Value_n.i < Value_Max.i)
                        {
                            Value_n.i += 1; HS_P.HS___.Vlume_Double = Taqsim__(Value_n.i - Value_Min.i, Value_Max.i - Value_Min.i);
                            if (Evant_Cange_Value.C != null) Evant_Cange_Value.C(Iam.Iam_); Timer_.Enabled = true;
                        }
                    }
                    void HS_P_HS_Event_Sent(My_Page s)
                    {
                        Value_n.i = HS_P.HS___.Get(Value_Min.i, Value_Max.i); Timer_.Enabled = true;
                        if (Evant_Cange_Value.C != null) Evant_Cange_Value.C(Iam.Iam_);
                    }
                    public void Set_Value(int Value)
                    {
                        Value_n.i = Value; HS_P.HS___.Vlume_Double = Taqsim__(Value_n.i - Value_Min.i, Value_Max.i - Value_Min.i);
                        if (Value_Timer_n.i > (Value_Max.i * 6)) { Value_Timer_n.i = (Value_Max.i * 6); }
                        Timer_.Enabled = true;
                    }
                    public void Set_Value_Fix(int Value)
                    {
                        Value_n.i = Value; HS_P.HS___.Vlume_Double = Taqsim__(Value_n.i - Value_Min.i, Value_Max.i - Value_Min.i);
                        Value_Timer_n.i = (Value_n.i * 6); Timer_.Enabled = true;
                    }
                    public Canges__ Evant_Cange_Value = new Canges__();
                    public int Value_Set_Images() { return (Value_Timer_n.i / 6); }
                    public void Set_Imags__()
                    {
                        int i; for (i = 0; i < Pag_I.Length; i++)
                        {
                            if (Set_Image[i] == true) { Pag_[i].Image = Pag_I[i]; Pag_[i].BackColor = Txt_col.c; }
                            else { Pag_[i].Image = null; Pag_[i].BackColor = Color.Transparent; }
                        }
                        if (6 < Pag_I.Length) Pag_[6].BackColor = Txt_Up_Col.c;
                    }
                    public void Set_Color__()
                    {
                        int i;
                        for (i = 0; i < 6; i++)
                        { if (Pag_[i].Image != null)Pag_[i].BackColor = Txt_col.c; else Pag_[i].BackColor = Color.Transparent; }
                        if (Pag_I.Length > 6) Pag_[6].BackColor = Txt_Up_Col.c;
                        if ((Value_n.i * 6) == Value_Timer_n.i) Pag_[2].BackColor = Txt_Up_Col.c;
                    }
                    Timer Timer_; int__ Value_n, Value_Timer_n, Value_Min, Value_Max;
                    void Timer_Tick(object s, EventArgs e)
                    {
                        int i = (Value_n.i * 6), x; x = i - Value_Timer_n.i; if (x < 0) x = -x;
                        if (x < 12) x = 1;
                        else if (x < 102) { x = x - 12; x = (int)(2 * Math.Sin((1.5708 * x) / 90)) + 1; }
                        else if (x < 192) { x = x - 102; x = (int)(2 * Math.Sin((1.5708 * x) / 90)) + 8; }
                        else x = 10;
                        if (i < Value_Timer_n.i) { Value_Timer_n.i -= x; Disp__(); if (Evant_Get_Image.C != null) Evant_Get_Image.C(Iam.Iam_); }
                        else if (i > Value_Timer_n.i) { Value_Timer_n.i += x; Disp__(); if (Evant_Get_Image.C != null) Evant_Get_Image.C(Iam.Iam_); }
                        else
                        {
                            Disp__(); if (Evant_Eqval.C != null) Evant_Eqval.C(Iam.Iam_);
                            Pag_[2].BackColor = Txt_Up_Col.c; Timer_.Enabled = false;
                        }
                    }
                    void Disp__()
                    {
                        int i = 3 - (Value_Timer_n.i % 6);
                        if (i >= 0) { Pag_[0].Location = Points_[i]; Pag_[0].Size = Sizes_[i]; }
                        else { Pag_[0].Location = Points_[0]; Pag_[0].Size = Sizes_[0]; }
                        i += 6; Pag_[1].Location = Points_[i]; Pag_[1].Size = Sizes_[i];
                        i += 6; Pag_[2].Location = Points_[i]; Pag_[2].Size = Sizes_[i];
                        i += 6; Pag_[3].Location = Points_[i]; Pag_[3].Size = Sizes_[i];
                        i += 6; Pag_[4].Location = Points_[i]; Pag_[4].Size = Sizes_[i];
                        i += 6;
                        if (i < 30) { Pag_[5].Location = Points_[i]; Pag_[5].Size = Sizes_[i]; }
                        else { Pag_[5].Location = Points_[0]; Pag_[5].Size = Sizes_[0]; }
                    }
                    void Create_Size_Point()
                    {
                        int i, j, k, w, h;
                        if (Pag_I.Length < 7)
                        {
                            if (Iam.Control__.Dock == DockStyle.Bottom)
                            {
                                j = (Iam.Nmaish_.Height * Pag_I[0].Width) / Pag_I[0].Height; k = Iam.Nmaish_.Width / 3;
                                if (j > k) { if (k > Pag_I[0].Width)w = Pag_I[0].Width; else w = k; }
                                else { if (j > Pag_I[0].Width)w = Pag_I[0].Width; else w = j; }
                                h = (Pag_I[0].Height * w) / Pag_I[0].Width;
                                if (h > Iam.Nmaish_.Height) { h = Iam.Nmaish_.Height; w = (Pag_I[0].Width * h) / Pag_I[0].Height; }
                                j = Iam.Nmaish_.Height / 2; k = (Iam.Nmaish_.Width / 2) - (w / 2);
                                for (i = 0; i < 30; i++)
                                {
                                    Sizes_[i] = new Size((int)(w * Math.Sin((i * 3.1415926535897932384626433832795) / 30))
                                        , (int)(h * Math.Sin((i * 3.1415926535897932384626433832795) / 30)));
                                    Points_[i] = new Point(((Iam.Nmaish_.Width / 2) + (int)(k * Math.Sin((i * 6.2831853) / 30)))
                                        - (Sizes_[i].Width / 2), j - (Sizes_[i].Height / 2));
                                }
                            }
                            else
                            {
                                j = (Iam.Nmaish_.Width * Pag_I[0].Height) / Pag_I[0].Width; k = Iam.Nmaish_.Height / 3;
                                if (j > k) { if (k > Pag_I[0].Height)w = Pag_I[0].Height; else w = k; }
                                else { if (j > Pag_I[0].Height)w = Pag_I[0].Height; else w = j; }
                                h = (Pag_I[0].Width * w) / Pag_I[0].Height;
                                if (h > Iam.Nmaish_.Width) { h = Iam.Nmaish_.Width; w = (Pag_I[0].Height * h) / Pag_I[0].Width; }
                                j = Iam.Nmaish_.Width / 2; k = (Iam.Nmaish_.Height / 2) - (w / 2);
                                for (i = 0; i < 30; i++)
                                {
                                    Sizes_[i] = new Size((int)(h * Math.Sin((i * 3.1415926535897932384626433832795) / 30))
                                        , (int)(w * Math.Sin((i * 3.1415926535897932384626433832795) / 30)));
                                    Points_[i] = new Point(j - (Sizes_[i].Width / 2)
                                        , ((Iam.Nmaish_.Height / 2) + (int)(k * Math.Sin((i * 6.2831853) / 30))) - (Sizes_[i].Height / 2));
                                }
                            }
                        }
                        else
                        {
                            if (Iam.Control__.Dock == DockStyle.Bottom)
                            {
                                j = (Iam.Nmaish_.Height * Pag_I[0].Width) / Pag_I[0].Height;
                                k = (j < Pag_I[0].Width) ? j : Pag_I[0].Width; if (k > (Iam.Nmaish_.Width / 4)) k = (Iam.Nmaish_.Width / 4);
                                Pag_[6].Size = new Size(k, (k * Pag_I[0].Height) / Pag_I[0].Width); k = (Iam.Nmaish_.Width - Pag_[6].Width) / 3;
                                if (j > k) { if (k > Pag_I[0].Width)w = Pag_I[0].Width; else w = k; }
                                else { if (j > Pag_I[0].Width)w = Pag_I[0].Width; else w = j; }
                                h = (Pag_I[0].Height * w) / Pag_I[0].Width;
                                if (h > Iam.Nmaish_.Height) { h = Iam.Nmaish_.Height; w = (Pag_I[0].Width * h) / Pag_I[0].Height; }
                                j = Iam.Nmaish_.Height / 2; k = ((Iam.Nmaish_.Width - Pag_[6].Width) / 2) - (w / 2);
                                for (i = 0; i < 30; i++)
                                {
                                    Sizes_[i] = new Size((int)(w * Math.Sin((i * 3.1415) / 30)), (int)(h * Math.Sin((i * 3.1415) / 30)));
                                    Points_[i] = new Point((((Iam.Nmaish_.Width - Pag_[6].Width) / 2) + (int)(k * Math.Sin((i * 6.2831853) / 30)))
                                        - (Sizes_[i].Width / 2), j - (Sizes_[i].Height / 2));
                                }
                            }
                            else
                            {
                                j = (Iam.Nmaish_.Width * Pag_I[0].Height) / Pag_I[0].Width;
                                k = (j < Pag_I[0].Height) ? j : Pag_I[0].Height; if (k > (Iam.Nmaish_.Height / 4)) k = (Iam.Nmaish_.Height / 4);
                                Pag_[6].Size = new Size((k * Pag_I[0].Width) / Pag_I[0].Height, k); k = (Iam.Nmaish_.Height - Pag_[6].Height) / 3;
                                if (j > k) { if (k > Pag_I[0].Height)w = Pag_I[0].Height; else w = k; }
                                else { if (j > Pag_I[0].Height)w = Pag_I[0].Height; else w = j; }
                                h = (Pag_I[0].Width * w) / Pag_I[0].Height;
                                if (h > Iam.Nmaish_.Width) { h = Iam.Nmaish_.Width; w = (Pag_I[0].Height * h) / Pag_I[0].Width; }
                                j = Iam.Nmaish_.Width / 2; k = ((Iam.Nmaish_.Height - Pag_[6].Height) / 2) - (w / 2);
                                for (i = 0; i < 30; i++)
                                {
                                    Sizes_[i] = new Size((int)(h * Math.Sin((i * 3.1415) / 30)), (int)(w * Math.Sin((i * 3.1415) / 30)));
                                    Points_[i] = new Point(j - (Sizes_[i].Width / 2)
                                        , (((Iam.Nmaish_.Height - Pag_[6].Height) / 2) + (int)(k * Math.Sin((i * 6.2831853) / 30)))
                                        - (Sizes_[i].Height / 2));
                                }
                            }
                            if (Iam.Control__.Dock == DockStyle.Bottom)
                                Pag_[6].Location = new Point(Iam.Nmaish_.Width - Pag_[6].Width, (Iam.Nmaish_.Height / 2) - (Pag_[6].Height / 2));
                            else
                                Pag_[6].Location = new Point((Iam.Nmaish_.Width / 2) - (Pag_[6].Width / 2), Iam.Nmaish_.Height - Pag_[6].Height);
                        }
                        if (Iam.Control__.Dock != DockStyle.Bottom)
                        {
                            Size S; Point P;
                            for (i = 1; i < 15; i++)
                            {
                                S = Sizes_[30 - i]; Sizes_[30 - i] = Sizes_[i]; Sizes_[i] = S;
                                P = Points_[30 - i]; Points_[30 - i] = Points_[i]; Points_[i] = P;
                            }
                        }
                        Set_Color__();
                    }
                    public Even__ Event_Pages_I = new Even__();
                    public void Sent_Event_Pages_I()
                    {
                        if (Event_Pages_I.C != null) Event_Pages_I.C(Iam.Nmaish_, (Iam.Control__.Dock == DockStyle.Bottom) ? true : false);
                        Pag_[2].BackColor = Txt_Up_Col.c;
                    }
                    public void Set_Now_Pages_I(Bitmap[] Pag_Image_7_Set)
                    { Pag_I = Pag_Image_7_Set; if (Pag_I[2] != null) { Create_Size_Point(); Disp__(); } }
                    void Iam_Nmaish__(object s, EventArgs e) { if (Pag_I[2] != null) { Create_Size_Point(); Disp__(); } }
                    Point[] Points_ = new Point[30]; Size[] Sizes_ = new Size[30]; bool[] Set_Image;
                    void Iam_Name_DoubleClick(object s, EventArgs e)
                    { if (Get_Control_Botom_or_Right() == 'B') Set_Control_Botom_or_Right('R'); else Set_Control_Botom_or_Right('B'); }
                    void Back__Bain_2_DockChanged(object s, EventArgs e)
                    { if (Back_.Bain_2.Dock == DockStyle.Bottom) Bain_2_Back.Curs_ = Cursors.SizeNS; else Bain_2_Back.Curs_ = Cursors.SizeWE; }
                    void Top_Mouse_Move(My_Page s)
                    {
                        int x = Iam.Iam_.Height, j = Min_Iam_H(), w = Iam.Iam_.Height - Top_Back.Get_H(); Iam.Iam_.Height = (w > j) ? w : j;
                        Iam_Panel.Top -= Iam.Iam_.Height - x; Set_Object_to_Detail();
                    }
                    void Botom_Mouse_Move(My_Page s)
                    { int j = Min_Iam_H(), w = Iam.Iam_.Height + Botom_Back.Get_H(); Iam.Iam_.Height = (w > j) ? w : j; Set_Object_to_Detail(); }
                    void Left_Mouse_Move(My_Page s)
                    {
                        int x = Iam.Iam_.Width, j = Min_Iam_W(), w = Iam.Iam_.Width - Left_Back.Get_W(); Iam.Iam_.Width = (w > j) ? w : j;
                        Iam_Panel.Left -= Iam.Iam_.Width - x; Set_Object_to_Detail();
                    }
                    void Right_Mouse_Move(My_Page s)
                    {
                        int j = Min_Iam_W(), w = Iam.Iam_.Width + Right_Back.Get_W(); Iam.Iam_.Width = (w > j) ? w : j;
                        Set_Object_to_Detail();
                    }
                    void Bain_1_Back_Mouse_Move(My_Page s)
                    {
                        int i = Max_Name_H(), j = Iam.Name_.Height + Bain_1_Back.Get_H(); Iam.Name_.Height = (j < i) ? j : i;
                        Set_Object_to_Detail();
                    }
                    void Mouse_Up_s_By_Set_Name(My_Page s) { Set_Name_(); Sent_Event_Pages_I(); }
                    void Mouse_S_Up(My_Page s) { Sent_Event_Pages_I(); }
                    void Bain_2_Back_Mouse_Move(My_Page s)
                    {
                        if (Get_Control_Botom_or_Right() == 'B')
                        { int i = Max_Control_W(), j = Iam.Control__.Height - Bain_2_Back.Get_H(); Iam.Control__.Height = (j < i) ? j : i; }
                        else
                        { int i = Max_Control_W(), j = Iam.Control__.Width - Bain_2_Back.Get_W(); Iam.Control__.Width = (j < i) ? j : i; }
                        Set_Object_to_Detail();
                    }
                }
                private class Control_NO_Control : Control_Cover
                {
                    Base_Mouse_Move_For_Obj Top_Back, Botom_Back, Left_Back, Right_Back, Bain_1_Back;
                    public Color__ Txt_Up_Col; Bitmap Pag_I; My_Page Pag_;
                    public void Create_It(My_Page Iam_Set, My_Page Icon_Set, My_Page Back_Set, Details_Controls Details_Set
                        , Color__ Color_Back_Set, Color__ Color_1_set, Color__ Color_2_set, Color__ Color_Top_Set
                        , Color__ Name_Color_set, Color__ Txt_Up_Color_set)
                    {
                        Iam_Panel = Iam_Set; Icon_Panel = Icon_Set; Back_Panel = Back_Set; I_Details = Details_Set;
                        col_1 = Color_1_set; col_2 = Color_2_set; col_Top = Color_Top_Set; Name_col = Name_Color_set;
                        Txt_Up_Col = Txt_Up_Color_set; Col_Back = Color_Back_Set; I_Details.Control_Botom_Or_Left = 'N'; Create_Cover(false);
                        Top_Back = new Base_Mouse_Move_For_Obj(Back_.Top_, Cursors.SizeNS);
                        Botom_Back = new Base_Mouse_Move_For_Obj(Back_.Botom_, Cursors.SizeNS);
                        Left_Back = new Base_Mouse_Move_For_Obj(Back_.Left_, Cursors.SizeWE);
                        Right_Back = new Base_Mouse_Move_For_Obj(Back_.Right_, Cursors.SizeWE);
                        Top_Back.Mouse_Move_Event += Top_Mouse_Move; Top_Back.Mouse_Up_Event += Mouse_S_Up;
                        Botom_Back.Mouse_Move_Event += Botom_Mouse_Move; Botom_Back.Mouse_Up_Event += Mouse_S_Up;
                        Left_Back.Mouse_Move_Event += Left_Mouse_Move; Left_Back.Mouse_Up_Event += Mouse_s_Up_by_Set_Name;
                        Right_Back.Mouse_Move_Event += Right_Mouse_Move; Right_Back.Mouse_Up_Event += Mouse_s_Up_by_Set_Name;
                        Bain_1_Back = new Base_Mouse_Move_For_Obj(Back_.Bain_1, Cursors.SizeNS);
                        Bain_1_Back.Mouse_Move_Event += Bain_1_Back_Mouse_Move; Bain_1_Back.Mouse_Up_Event += Mouse_s_Up_by_Set_Name;
                        Pag_ = new My_Page(); Iam.Nmaish_.Controls.Add(Pag_); Iam.Nmaish_.SizeChanged += Iam_Nmaish_Resize;
                    }
                    void Iam_Nmaish_Resize(object s, EventArgs e)
                    {
                        if (Pag_I != null)
                        {
                            int w = (Pag_I.Width > Iam.Nmaish_.Width) ? Iam.Nmaish_.Width : Pag_I.Width, h; h = (w * Pag_I.Height) / Pag_I.Width;
                            if (h > Iam.Nmaish_.Height) h = Iam.Nmaish_.Height; w = (h * Pag_I.Width) / Pag_I.Height; Pag_.Size = new Size(w, h);
                            Pag_.Location = new Point((Iam.Nmaish_.Width / 2) - (Pag_.Width / 2), (Iam.Nmaish_.Height / 2) - (Pag_.Height / 2));
                            Set_Imags__();
                        }
                    }
                    public Even__ Event_Imags = new Even__();
                    public void Sent_Event_Imags()
                    {
                        if (Event_Imags.C != null) Event_Imags.C(Iam.Nmaish_, true);
                        if (Pag_I != null)
                        {
                            int w = (Pag_I.Width > Iam.Nmaish_.Width) ? Iam.Nmaish_.Width : Pag_I.Width, h; h = (w * Pag_I.Height) / Pag_I.Width;
                            if (h > Iam.Nmaish_.Height) h = Iam.Nmaish_.Height; w = (h * Pag_I.Width) / Pag_I.Height; Pag_.Size = new Size(w, h);
                            Pag_.Location = new Point((Iam.Nmaish_.Width / 2) - (Pag_.Width / 2), (Iam.Nmaish_.Height / 2) - (Pag_.Height / 2));
                            Set_Imags__();
                        }
                    }
                    public void Set_Now_Imags(Bitmap I) { Pag_I = I; }
                    public void Set_Imags__() { Pag_.Image = Pag_I; Set_Color__(); }
                    public void Set_Color__() { if (Pag_.Image != null)Pag_.BackColor = Txt_Up_Col.c; else Pag_.BackColor = Color.Transparent; }
                    void Top_Mouse_Move(My_Page s)
                    {
                        int x = Iam.Iam_.Height, j = Min_Iam_H(), w = Iam.Iam_.Height - Top_Back.Get_H(); Iam.Iam_.Height = (w > j) ? w : j;
                        Iam_Panel.Top -= Iam.Iam_.Height - x; Set_Object_to_Detail();
                    }
                    void Botom_Mouse_Move(My_Page s)
                    { int j = Min_Iam_H(), w = Iam.Iam_.Height + Botom_Back.Get_H(); Iam.Iam_.Height = (w > j) ? w : j; Set_Object_to_Detail(); }
                    void Left_Mouse_Move(My_Page s)
                    {
                        int x = Iam.Iam_.Width, j = Min_Iam_W(), w = Iam.Iam_.Width - Left_Back.Get_W(); Iam.Iam_.Width = (w > j) ? w : j;
                        Iam_Panel.Left -= Iam.Iam_.Width - x; Set_Object_to_Detail();
                    }
                    void Right_Mouse_Move(My_Page s)
                    {
                        int j = Min_Iam_W(), w = Iam.Iam_.Width + Right_Back.Get_W(); Iam.Iam_.Width = (w > j) ? w : j;
                        Set_Object_to_Detail();
                    }
                    void Bain_1_Back_Mouse_Move(My_Page s)
                    {
                        int i = Max_Name_H(), j = Iam.Name_.Height + Bain_1_Back.Get_H(); Iam.Name_.Height = (j < i) ? j : i;
                        Set_Object_to_Detail();
                    }
                    void Mouse_s_Up_by_Set_Name(My_Page s) { Set_Name_(); Sent_Event_Imags(); }
                    void Mouse_S_Up(My_Page s) { Sent_Event_Imags(); }
                }
                private class Control_Txt_WE : Control_Cover
                {
                    Base_Mouse_Move_For_Obj Top_Back, Botom_Back, Left_Back, Right_Back; Color__ Txt_Col; My_Page Back_L, Back_R;
                    public void Create_It(My_Page Iam_Set, My_Page Icon_Set, My_Page Back_Set, Details_Controls Details_Set, Color__ Color_Back_Set
                        , Color__ Color_1_set, Color__ Color_2_set, Color__ Color_Top_Set, Color__ Name_Color_set, Color__ Txt_Color_set
                        , Bitmap I_Back_L_Set, Bitmap I_Back_R_Set)
                    {
                        Iam_Panel = Iam_Set; Icon_Panel = Icon_Set; Back_Panel = Back_Set; I_Details = Details_Set; col_1 = Color_1_set;
                        col_2 = Color_2_set; col_Top = Color_Top_Set; I_Back_L = I_Back_L_Set; I_Back_R = I_Back_R_Set; Col_Back = Color_Back_Set;
                        Name_col = Name_Color_set; Txt_Col = Txt_Color_set; I_Details.Control_Botom_Or_Left = 'B'; Create_Cover(false);
                        Top_Back = new Base_Mouse_Move_For_Obj(Back_.Top_, Cursors.SizeNS);
                        Botom_Back = new Base_Mouse_Move_For_Obj(Back_.Botom_, Cursors.SizeNS);
                        Left_Back = new Base_Mouse_Move_For_Obj(Back_.Left_, Cursors.SizeWE);
                        Right_Back = new Base_Mouse_Move_For_Obj(Back_.Right_, Cursors.SizeWE);
                        Top_Back.Mouse_Move_Event += Top_Mouse_Move; Top_Back.Mouse_Up_Event += Top_Mouse_Up;
                        Botom_Back.Mouse_Move_Event += Botom_Mouse_Move;
                        Left_Back.Mouse_Move_Event += Left_Mouse_Move; Left_Back.Mouse_Up_Event += Mouse_S_Up;
                        Right_Back.Mouse_Move_Event += Right_Mouse_Move; Right_Back.Mouse_Up_Event += Mouse_S_Up;
                        Back_L = new My_Page(); Back_R = new My_Page(); Iam.Nmaish_.Controls.Add(Back_L); Iam.Nmaish_.Controls.Add(Back_R);
                        Back_L.Dock = DockStyle.Left; Back_R.Dock = DockStyle.Right;
                    }
                    public void Font_Heght(int Font_H)
                    {
                        if (Font_H < 30) Font_H = 30; else if (Font_H > 255) Font_H = 255; bool P_Back = (Iam_Panel.Width < 10) ? true : false;
                        Iam.Iam_.Height = Iam.Name_.Height + 4 + Iam.Control__.Height + Font_H; Set_Back_Imags__();
                        I_Details.This_Size.Height = Iam.Iam_.Height; if (P_Back == true) { Iam_Panel.Size = new Size(1, 1); }
                        Sent_Evant();
                    }
                    Bitmap I_Back_L, I_Back_R;
                    void Set_Back_Imags__() { Back_L.Width = Back_R.Width = Iam.Nmaish_.Height; Back_L.Image = I_Back_L; Back_R.Image = I_Back_R; }
                    public void Set_Imags__(Bitmap I) { Iam.Nmaish_.Image = I; Set_Color__(); }
                    public void Set_Color__()
                    { if (Iam.Nmaish_.Image != null)Iam.Nmaish_.BackColor = Txt_Col.c; else Iam.Nmaish_.BackColor = Color.Transparent; }
                    public Canges__ Evant_Set_Image = new Canges__();
                    public void Sent_Evant()
                    {
                        if (Evant_Set_Image.C != null)
                        {
                            if (Iam.Nmaish_.Image == null) { Evant_Set_Image.C(Iam.Nmaish_); }
                            else if (Iam.Nmaish_.Width != Iam.Nmaish_.Image.Width | Iam.Nmaish_.Height != Iam.Nmaish_.Image.Height)
                            { Evant_Set_Image.C(Iam.Nmaish_); }
                        }
                    }
                    void Top_Mouse_Move(My_Page s)
                    {
                        int x = Iam.Name_.Height, j = Max_Name_H(), h = Iam.Name_.Height - Top_Back.Get_H(); Iam.Name_.Height = (h < j) ? h : j;
                        Iam_Panel.Top -= Iam.Name_.Height - x; Iam.Iam_.Height += Iam.Name_.Height - x; Set_Object_to_Detail();
                    }
                    void Botom_Mouse_Move(My_Page s)
                    {
                        int x = Iam.Control__.Height, j = Max_Control_W(), h = Iam.Control__.Height + Botom_Back.Get_H();
                        Iam.Control__.Height = (h < j) ? h : j; Iam.Iam_.Height += Iam.Control__.Height - x; Set_Object_to_Detail();
                    }
                    void Left_Mouse_Move(My_Page s)
                    {
                        int x = Iam.Iam_.Width, j = Min_Iam_W(), w; if (j < (Iam.Nmaish_.Height * 4)) j = Iam.Nmaish_.Height * 4;
                        w = Iam.Iam_.Width - Left_Back.Get_W(); Iam.Iam_.Width = (w > j) ? w : j;
                        Iam_Panel.Left -= Iam.Iam_.Width - x; Set_Object_to_Detail();
                    }
                    void Right_Mouse_Move(My_Page s)
                    {
                        int j = Min_Iam_W(), w; if (j < (Iam.Nmaish_.Height * 4)) j = Iam.Nmaish_.Height * 4;
                        w = Iam.Iam_.Width + Right_Back.Get_W(); Iam.Iam_.Width = (w > j) ? w : j; Set_Object_to_Detail();
                    }
                    void Top_Mouse_Up(My_Page s) { Set_Name_(); }
                    void Mouse_S_Up(My_Page s) { Sent_Evant(); Set_Name_(); }
                }
                private class Control_Txt_NS : Control_Cover
                {
                    Base_Mouse_Move_For_Obj Top_Back, Botom_Back, Left_Back, Right_Back, Bain_1_Back, Bain_2_Back; public Color__ Txt_col;
                    Bitmap[] Name_S; int__ Name_n;
                    public void Create_It(My_Page Iam_Set, My_Page Icon_Set, My_Page Back_Set, Details_Controls Details_Set
                        , int__ Name_n_Set, Color__ Color_Back_Set, Color__ Color_1_set, Color__ Color_2_set, Color__ Color_Top_Set
                        , Color__ Name_Color_set, Color__ Txt_Color_set)
                    {
                        Iam_Panel = Iam_Set; Icon_Panel = Icon_Set; Back_Panel = Back_Set; I_Details = Details_Set;
                        col_1 = Color_1_set; col_2 = Color_2_set; col_Top = Color_Top_Set; Name_col = Name_Color_set;
                        Txt_col = Txt_Color_set; Name_n = Name_n_Set; Col_Back = Color_Back_Set; Enable_L = new bool__(); Enable_R = new bool__();
                        if (Name_n.i > 0) Enable_L.b = true; else Enable_L.b = false; Enable_R.b = false;
                        I_Details.Control_Botom_Or_Left = 'R'; Create_Cover(true);
                        Top_Back = new Base_Mouse_Move_For_Obj(Back_.Top_, Cursors.SizeNS);
                        Botom_Back = new Base_Mouse_Move_For_Obj(Back_.Botom_, Cursors.SizeNS);
                        Left_Back = new Base_Mouse_Move_For_Obj(Back_.Left_, Cursors.SizeWE);
                        Right_Back = new Base_Mouse_Move_For_Obj(Back_.Right_, Cursors.SizeWE);
                        Top_Back.Mouse_Move_Event += Top_Mouse_Move; Top_Back.Mouse_Up_Event += Mouse_s_Up;
                        Botom_Back.Mouse_Move_Event += Botom_Mouse_Move; Botom_Back.Mouse_Up_Event += Mouse_s_Up;
                        Left_Back.Mouse_Move_Event += Left_Mouse_Move; Left_Back.Mouse_Up_Event += Mouse_s_Up_by_Set_Name;
                        Right_Back.Mouse_Move_Event += Right_Mouse_Move; Right_Back.Mouse_Up_Event += Mouse_s_Up_by_Set_Name;
                        Bain_1_Back = new Base_Mouse_Move_For_Obj(Back_.Bain_1, Cursors.SizeNS);
                        Bain_2_Back = new Base_Mouse_Move_For_Obj(Back_.Bain_2, Cursors.SizeWE);
                        Bain_1_Back.Mouse_Move_Event += Bain_1_Back_Mouse_Move; Bain_1_Back.Mouse_Up_Event += Mouse_s_Up_by_Set_Name;
                        Bain_2_Back.Mouse_Move_Event += Bain_2_Back_Mouse_Move; Bain_2_Back.Mouse_Up_Event += Mouse_s_Up;
                        L_.My_Click.C += L_My_Click; R_.My_Click.C += R_My_Click;
                        Timer_ = new Timer(); Timer_.Tick += Timer_Tick; Timer_.Interval = 40; Timer_.Enabled = false; n_ = Name_n.i * 5;
                    }
                    Timer Timer_; int n_; Graphics G;
                    void Timer_Tick(object s, EventArgs e)
                    {
                        int i = Name_n.i * 5; G.Clear(Color.Black);
                        if (i > n_) { n_ += 1; } else if (i < n_) { n_ -= 1; }
                        if (i == n_) { Timer_.Enabled = false; if (Event_Cange_Name.C != null)Event_Cange_Name.C(Iam.Nmaish_); }
                        i = (Name__.Width / 2) - (((n_ % 5) * Name__.Width) / 5); DrawImage_(Name_S[(n_ / 5)], i - (Name_S[(n_ / 5)].Width / 2));
                        if (((n_ / 5) + 1) < Name_S.Length) { i += Name__.Width; DrawImage_(Name_S[(n_ / 5) + 1], i - (Name_S[(n_ / 5) + 1].Width / 2)); }
                        Iam.Name_P.Name_.Image = Name__;
                    }
                    void DrawImage_(Bitmap I, int x)
                    {
                        int i; byte j, y = (byte)((Name__.Height / 2) - (I.Height / 2));
                        for (i = 0; i < I.Width; i++)
                            for (j = 0; j < I.Height; j++)
                                if (I.GetPixel(i, j) != Color.Black & (x + i) >= 0 & (x + i) < Name__.Width)
                                {
                                    Name__.SetPixel(x + i, y + j, I.GetPixel(i, j));
                                }
                                else if ((x + i) < 0 | (x + i) >= Name__.Width) { j = (byte)I.Height; }
                    }
                    void L_My_Click(My_Page P)
                    {
                        if (Name_n.i > 0)
                        {
                            Name_n.i -= 1;
                            if (Name_n.i <= 0) { Enable_L.b = false; LName_B_color.Color_Set(); }
                            if (Name_n.i < (Name_S.Length - 1)) { Enable_R.b = true; RName_B_color.Color_Set(); }
                            Timer_.Enabled = true;
                        }
                    }
                    void R_My_Click(My_Page P)
                    {
                        if (Name_n.i < (Name_S.Length - 1))
                        {
                            Name_n.i += 1; if (Name_n.i > 0) { Enable_L.b = true; LName_B_color.Color_Set(); }
                            if (Name_n.i >= (Name_S.Length - 1)) { Enable_R.b = false; RName_B_color.Color_Set(); }
                            Timer_.Enabled = true;
                        }
                    }
                    Bitmap Name__;
                    public Bitmap Set_Name_S_(Bitmap[] Name_S_Set)
                    {
                        int i = 0, j = 0, k; Name_S = Name_S_Set;
                        for (k = 0; k < Name_S.Length; k++)
                        { if (i < Name_S[k].Width)i = Name_S[k].Width; if (j < Name_S[k].Height)j = Name_S[k].Height; }
                        Name__ = new Bitmap(i, j); G = Graphics.FromImage(Name__); G.Clear(Color.Black);
                        DrawImage_(Name_S[Name_n.i], (Name__.Width / 2) - (Name_S[Name_n.i].Width / 2));
                        if (Name_n.i < (Name_S.Length - 1)) Enable_R.b = true; else Enable_R.b = false; RName_B_color.Color_Set();
                        return Name__;
                    }
                    public Canges__ Evant_Set_Image = new Canges__(), Event_Cange_Name = new Canges__();
                    public void Sent_Evant()
                    {
                        if (Evant_Set_Image.C != null)
                        {
                            if (Iam.Nmaish_.Image == null) { Evant_Set_Image.C(Iam.Nmaish_); }
                            else if (Iam.Nmaish_.Width != Iam.Nmaish_.Image.Width | Iam.Nmaish_.Height != Iam.Nmaish_.Image.Height)
                            { Evant_Set_Image.C(Iam.Nmaish_); }
                        }
                    }
                    public void Set_Imag__(Bitmap I) { Iam.Nmaish_.Image = I; Set_Color__(); }
                    public void Set_Color__()
                    { if (Iam.Nmaish_.Image == null) Iam.Nmaish_.BackColor = Color.Transparent; else Iam.Nmaish_.BackColor = Txt_col.c; }
                    void Top_Mouse_Move(My_Page s)
                    {
                        int x = Iam.Iam_.Height, j = Min_Iam_H(), w; if (j < (33 + Iam.Name_.Height)) j = (33 + Iam.Name_.Height);
                        w = Iam.Iam_.Height - Top_Back.Get_H(); Iam.Iam_.Height = (w > j) ? w : j;
                        Iam_Panel.Top -= Iam.Iam_.Height - x; Set_Object_to_Detail();
                    }
                    void Botom_Mouse_Move(My_Page s)
                    {
                        int j = Min_Iam_H(), w; if (j < (33 + Iam.Name_.Height)) j = (33 + Iam.Name_.Height);
                        w = Iam.Iam_.Height + Botom_Back.Get_H(); Iam.Iam_.Height = (w > j) ? w : j; Set_Object_to_Detail();
                    }
                    void Left_Mouse_Move(My_Page s)
                    {
                        int x = Iam.Iam_.Width, j = Min_Iam_W(), w; if (j < (153 + Iam.Control__.Width)) j = (153 + Iam.Control__.Width);
                        w = Iam.Iam_.Width - Left_Back.Get_W(); Iam.Iam_.Width = (w > j) ? w : j;
                        Iam_Panel.Left -= Iam.Iam_.Width - x; Set_Object_to_Detail();
                    }
                    void Right_Mouse_Move(My_Page s)
                    {
                        int j = Min_Iam_W(), w; if (j < (153 + Iam.Control__.Width)) j = (153 + Iam.Control__.Width);
                        w = Iam.Iam_.Width + Right_Back.Get_W(); Iam.Iam_.Width = (w > j) ? w : j; Set_Object_to_Detail();
                    }
                    void Bain_1_Back_Mouse_Move(My_Page s)
                    {
                        int i = Max_Name_H(), w; if (i > (Iam.Iam_.Height - 33)) i = (Iam.Iam_.Height - 33);
                        w = Iam.Name_.Height + Bain_1_Back.Get_H(); Iam.Name_.Height = (w < i) ? w : i;
                        Set_Object_to_Detail();
                    }
                    void Mouse_s_Up_by_Set_Name(My_Page s) { Set_Name_(); Sent_Evant(); }
                    void Mouse_s_Up(My_Page s) { Sent_Evant(); }
                    void Bain_2_Back_Mouse_Move(My_Page s)
                    {
                        int i = Max_Control_W(), w; if (i > (Iam.Iam_.Width - 153)) i = (Iam.Iam_.Width - 153);
                        w = Iam.Control__.Width - Bain_2_Back.Get_W(); Iam.Control__.Width = (w < i) ? w : i; Set_Object_to_Detail();
                    }
                }
                private class Control_Player_Icons
                {
                    public My_Page Play_, Voise_, Name_Fill_, Fil_N_L, Fil_N_R, Bain_1, Bain_2; My_Page Iam;
                    public Control_Player_Icons(My_Page Iam_Set)
                    {
                        Iam = Iam_Set; Play_ = new My_Page(); Voise_ = new My_Page(); Name_Fill_ = new My_Page();
                        Fil_N_L = new My_Page(); Fil_N_R = new My_Page(); Bain_1 = new My_Page(); Bain_2 = new My_Page();
                        Iam.Controls.Add(Name_Fill_); Iam.Controls.Add(Fil_N_L); Iam.Controls.Add(Fil_N_R);
                        Iam.Controls.Add(Bain_2); Iam.Controls.Add(Voise_); Iam.Controls.Add(Bain_1); Iam.Controls.Add(Play_);
                        Play_.Dock = DockStyle.Left; Bain_1.Dock = DockStyle.Left; Voise_.Dock = DockStyle.Left;
                        Bain_2.Dock = DockStyle.Left; Fil_N_L.Dock = DockStyle.Left; Fil_N_R.Dock = DockStyle.Right;
                        Name_Fill_.Dock = DockStyle.Fill; Bain_1.Width = Bain_2.Width = 1;
                    }
                }
                private class Control_Player : Control_Cover
                {
                    Base_Mouse_Move_For_Obj Top_Back, Botom_Back, Left_Back, Right_Back; Color__ Icon_Col_1, Icon_Col_2, Txt_Up_Col;
                    Control_Player_Icons Ico_Icon_, Ico_Iam; public Base_Icon_Play Play_; Base_Icon_T_B_L_R F_L, F_R; Base_Icon_Vaise Voise_;
                    My_Player Player_; Base_BackColor Play_Color, Voise_Color, L_Color, R_Color; Bitmap[] Files_Name;
                    public void Create_It(My_Page Iam_Set, My_Page Icon_Set, My_Page Back_Set, Details_Controls Details_Set
                        , Color__ Color_Back_Set, Color__ Color_1_set, Color__ Color_2_set, Color__ Color_Top_Set, Color__ Name_Color_set, Color__ Icon_Col_1_Set
                        , Color__ Icon_Col_2_Set, Color__ Txt_Up_Col_Set, My_Player Player_Set, int__ Fil_Name_n_Set)
                    {
                        Iam_Panel = Iam_Set; Icon_Panel = Icon_Set; Back_Panel = Back_Set; I_Details = Details_Set;
                        col_1 = Color_1_set; col_2 = Color_2_set; col_Top = Color_Top_Set; Name_col = Name_Color_set;
                        Icon_Col_1 = Icon_Col_1_Set; Player_ = Player_Set; Col_Back = Color_Back_Set; Icon_Col_2 = Icon_Col_2_Set;
                        I_Details.Control_Botom_Or_Left = 'N'; Create_Cover(false);
                        Txt_Up_Col = Txt_Up_Col_Set; Fil_Name_n = Fil_Name_n_Set;
                        Top_Back = new Base_Mouse_Move_For_Obj(Back_.Top_, Cursors.SizeNS);
                        Botom_Back = new Base_Mouse_Move_For_Obj(Back_.Botom_, Cursors.SizeNS);
                        Left_Back = new Base_Mouse_Move_For_Obj(Back_.Left_, Cursors.SizeWE);
                        Right_Back = new Base_Mouse_Move_For_Obj(Back_.Right_, Cursors.SizeWE);
                        Top_Back.Mouse_Move_Event += Top_Mouse_Move; Top_Back.Mouse_Up_Event += Mouse_s_Up_Set_Name_;
                        Botom_Back.Mouse_Move_Event += Botom_Mouse_Move; Botom_Back.Mouse_Up_Event += Botom_Mouse_Up;
                        Left_Back.Mouse_Move_Event += Left_Mouse_Move; Left_Back.Mouse_Up_Event += Mouse_s_Up_Set_Name_;
                        Right_Back.Mouse_Move_Event += Right_Mouse_Move; Right_Back.Mouse_Up_Event += Mouse_s_Up_Set_Name_;
                        Ico_Icon_ = new Control_Player_Icons(Icon_.Nmaish_); Ico_Iam = new Control_Player_Icons(Iam.Nmaish_);
                        Ico_Iam.Play_.Width = Iam.Nmaish_.Height; Ico_Iam.Fil_N_L.Width = Ico_Iam.Fil_N_R.Width = Iam.Nmaish_.Height / 2;
                        Ico_Iam.Voise_.Width = (Iam.Nmaish_.Width - (Iam.Nmaish_.Height * 2) - 2) / 4;
                        new Set_Siz_Loc_To_Other(Ico_Iam.Play_, Ico_Icon_.Play_); new Set_Siz_Loc_To_Other(Ico_Iam.Voise_, Ico_Icon_.Voise_);
                        new Set_Siz_Loc_To_Other(Ico_Iam.Fil_N_L, Ico_Icon_.Fil_N_L); new Set_Siz_Loc_To_Other(Ico_Iam.Fil_N_R, Ico_Icon_.Fil_N_R);
                        F_L = new Base_Icon_T_B_L_R(); F_L.My_Create_It(Ico_Iam.Fil_N_L, Ico_Icon_.Fil_N_L); F_L.My_Click.C += F_L_My_Click;
                        F_R = new Base_Icon_T_B_L_R(); F_R.My_Create_It(Ico_Iam.Fil_N_R, Ico_Icon_.Fil_N_R); F_R.My_Click.C += F_R_My_Click;
                        Play_ = new Base_Icon_Play(); Play_.Create_It(Ico_Iam.Play_, Ico_Icon_.Play_, null);
                        Voise_ = new Base_Icon_Vaise(); Voise_.My_Create_It(Ico_Iam.Voise_, Ico_Icon_.Voise_);
                        Play_Color = new Base_BackColor(); Play_Color.Create_It(Ico_Iam.Play_, Icon_Col_1, Icon_Col_2, null, null);
                        Play_Color.Set_Object_Events(Ico_Icon_.Play_);
                        Voise_Color = new Base_BackColor(); Voise_Color.Create_It(Ico_Iam.Voise_, Icon_Col_1, Icon_Col_2, null, null);
                        Voise_Color.Set_Object_Events(Ico_Icon_.Voise_);
                        if (Fil_Name_n.i > 0) Enable_L.b = true; else Enable_L.b = false; Enable_R.b = false;
                        L_Color = new Base_BackColor(); L_Color.Create_It(Ico_Icon_.Fil_N_L, col_1, col_2, col_1, Enable_L);
                        L_Color.Set_Object_Events(Ico_Iam.Fil_N_L);
                        R_Color = new Base_BackColor(); R_Color.Create_It(Ico_Icon_.Fil_N_R, col_1, col_2, col_1, Enable_R);
                        R_Color.Set_Object_Events(Ico_Iam.Fil_N_R); Ico_Iam.Fil_N_L.BackColor = Ico_Iam.Fil_N_R.BackColor = Name_col.c;
                        Voise_.Event_Move.C += Voise__Event_Move; Voise_.Valume_Double = Taaqsim_(Player_.settings.volume, 100);
                        Timer_ = new Timer(); Timer_.Tick += Timer_Tick; Timer_.Interval = 40; Timer_.Enabled = false; n_ = Fil_Name_n.i * 5;
                    }
                    Timer Timer_; int n_; Bitmap Fil_Name_I; Graphics G; int__ Fil_Name_n; bool__ Enable_L = new bool__(), Enable_R = new bool__();
                    void Timer_Tick(object s, EventArgs e)
                    {
                        int i = Fil_Name_n.i * 5; G.Clear(Color.Black);
                        if (i > n_) { n_ += 1; } else if (i < n_) { n_ -= 1; }
                        if (i == n_) { Timer_.Enabled = false; }
                        i = (Fil_Name_I.Width / 2) - (((n_ % 5) * Fil_Name_I.Width) / 5); DrawImage_(Files_Name[(n_ / 5)], i - (Files_Name[(n_ / 5)].Width / 2));
                        if (((n_ / 5) + 1) < Files_Name.Length)
                        { i += Fil_Name_I.Width; DrawImage_(Files_Name[(n_ / 5) + 1], i - (Files_Name[(n_ / 5) + 1].Width / 2)); }
                        Ico_Iam.Name_Fill_.Image = Fil_Name_I;
                    }
                    void F_L_My_Click(My_Page P)
                    {
                        if (Fil_Name_n.i > 0) { Fil_Name_n.i -= 1; Timer_.Enabled = true; }
                        Enable_R.b = (Fil_Name_n.i < (Files_Name.Length - 1)) ? true : false; R_Color.Color_Set();
                        Enable_L.b = (Fil_Name_n.i > 0) ? true : false; L_Color.Color_Set();
                    }
                    void F_R_My_Click(My_Page P)
                    {
                        if (Fil_Name_n.i < (Files_Name.Length - 1)) { Fil_Name_n.i += 1; Timer_.Enabled = true; }
                        Enable_R.b = (Fil_Name_n.i < (Files_Name.Length - 1)) ? true : false; R_Color.Color_Set();
                        Enable_L.b = (Fil_Name_n.i > 0) ? true : false; L_Color.Color_Set();
                    }
                    public Even__ Evan_Files_Name_S = new Even__();
                    public void Sent_Evan_Files_Name_S() { if (Evan_Files_Name_S.C != null)Evan_Files_Name_S.C(Ico_Iam.Name_Fill_, true); }
                    public void Set_Files_Name_S(Bitmap[] Files_Name_Set)
                    {
                        Files_Name = Files_Name_Set; int i, W = 0; bool Panel_Bac = (Iam_Panel.Width < 5) ? true : false;
                        for (i = 0; i < Files_Name.Length; i++) { if (Files_Name[i].Width > W) { W = Files_Name[i].Width; } }
                        Fil_Name_I = new Bitmap(W, Files_Name[0].Height); G = Graphics.FromImage(Fil_Name_I); G.Clear(Color.Black);
                        DrawImage_(Files_Name[Fil_Name_n.i], (Fil_Name_I.Width / 2) - (Files_Name[Fil_Name_n.i].Width / 2));
                        if (Iam.Iam_.Width < ((Iam.Nmaish_.Height * 2) + 4 + 100 + Fil_Name_I.Width))
                        { Iam.Iam_.Width = ((Iam.Nmaish_.Height * 2) + 4 + 100 + Fil_Name_I.Width); Set_Name_(); }
                        W = (Iam.Nmaish_.Width - Iam.Nmaish_.Height - ((Iam.Nmaish_.Height / 2) * 2) - 2);
                        Ico_Iam.Voise_.Width = W - Fil_Name_I.Width;
                        I_Details.This_Size = new Size(Iam.Iam_.Width, Iam.Iam_.Height); if (Panel_Bac == true) Iam_Panel.Size = new Size(1, 1);
                        Ico_Iam.Name_Fill_.Image = Fil_Name_I; Ico_Iam.Name_Fill_.BackColor = Txt_Up_Col.c;
                        Enable_R.b = (Fil_Name_n.i < (Files_Name.Length - 1)) ? true : false; R_Color.Color_Set();
                    }
                    void DrawImage_(Bitmap I, int x)
                    {
                        int i; byte j, y = (byte)((Fil_Name_I.Height / 2) - (I.Height / 2));
                        for (i = 0; i < I.Width; i++)
                            for (j = 0; j < I.Height; j++)
                                if (I.GetPixel(i, j) != Color.Black & (x + i) >= 0 & (x + i) < Fil_Name_I.Width)
                                {
                                    Fil_Name_I.SetPixel(x + i, y + j, I.GetPixel(i, j));
                                }
                                else if ((x + i) < 0 | (x + i) >= Fil_Name_I.Width) { j = (byte)I.Height; }
                    }
                    void Voise__Event_Move(My_Page P) { Player_.settings.volume = Voise_.Get(100); }
                    double Taaqsim_(double a, double b) { return a / b; }
                    public void Set_Color__()
                    {
                        Play_Color.Color_Set(); Voise_Color.Color_Set(); L_Color.Color_Set(); R_Color.Color_Set(); Ico_Iam.Name_Fill_.BackColor = Txt_Up_Col.c;
                        Ico_Iam.Fil_N_L.BackColor = Ico_Iam.Fil_N_R.BackColor = Name_col.c;
                    }
                    void Top_Mouse_Move(My_Page s)
                    {
                        int x = Iam.Name_.Height, j = Max_Name_H(), h = Iam.Name_.Height - Top_Back.Get_H(); Iam.Name_.Height = (h < j) ? h : j;
                        Iam_Panel.Top -= Iam.Name_.Height - x; Iam.Iam_.Height += Iam.Name_.Height - x; Set_Object_to_Detail();
                    }
                    void Mouse_s_Up_Set_Name_(My_Page s) { Set_Name_(); }
                    void Botom_Mouse_Move(My_Page s)
                    {
                        int j = Min_Iam_H(), h = Iam.Iam_.Height + Botom_Back.Get_H();
                        if (j < (Iam.Name_.Height + 3 + 20)) j = (Iam.Name_.Height + 3 + 20);
                        if (h > (80 + Iam.Name_.Height + 3)) h = (80 + Iam.Name_.Height + 3);
                        Iam.Iam_.Height = (h > j) ? h : j;
                        j = ((Iam.Nmaish_.Height * Fil_Name_I.Width) / Fil_Name_I.Height);
                        h = Iam.Nmaish_.Width - Iam.Nmaish_.Height - Iam.Nmaish_.Height - 2 - 100;
                        if (h < j)
                        {
                            h = ((Iam.Nmaish_.Width - 102) * Fil_Name_I.Height) / (Fil_Name_I.Width + Fil_Name_I.Height + Fil_Name_I.Height);
                            Iam.Iam_.Height -= Iam.Nmaish_.Height - h; Ico_Iam.Voise_.Width = 100;
                        }
                        else { Ico_Iam.Voise_.Width = Iam.Nmaish_.Width - Iam.Nmaish_.Height - Iam.Nmaish_.Height - 2 - j; }
                        Ico_Iam.Play_.Width = Iam.Nmaish_.Height; Ico_Iam.Fil_N_L.Width = Ico_Iam.Fil_N_R.Width = Iam.Nmaish_.Height / 2;
                        Set_Object_to_Detail();
                    }
                    void Botom_Mouse_Up(My_Page s) { Sent_Evan_Files_Name_S(); }
                    void Left_Mouse_Move(My_Page s)
                    {
                        int x = Iam.Iam_.Width, j = Min_Iam_W(), w = Iam.Iam_.Width - Left_Back.Get_W();
                        if (j < ((Iam.Nmaish_.Height * 2) + 4 + 100 + Fil_Name_I.Width)) j = ((Iam.Nmaish_.Height * 2) + 4 + 100 + Fil_Name_I.Width);
                        Iam.Iam_.Width = (w > j) ? w : j; Iam_Panel.Left -= Iam.Iam_.Width - x;
                        j = (Iam.Nmaish_.Width - Iam.Nmaish_.Height - ((Iam.Nmaish_.Height / 2) * 2) - 2);
                        Ico_Iam.Voise_.Width = j - Fil_Name_I.Width; Set_Object_to_Detail();
                    }
                    void Right_Mouse_Move(My_Page s)
                    {
                        int j = Min_Iam_W(), w = Iam.Iam_.Width + Right_Back.Get_W();
                        if (j < ((Iam.Nmaish_.Height * 2) + 4 + 100 + Fil_Name_I.Width)) j = ((Iam.Nmaish_.Height * 2) + 4 + 100 + Fil_Name_I.Width);
                        Iam.Iam_.Width = (w > j) ? w : j;
                        j = (Iam.Nmaish_.Width - Iam.Nmaish_.Height - ((Iam.Nmaish_.Height / 2) * 2) - 2);
                        Ico_Iam.Voise_.Width = j - Fil_Name_I.Width; Set_Object_to_Detail();
                    }
                }
                //^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^// Get Control s            
                public Canges__ Close_Controls; public Even__ Controls_Set_Name;
                //++++++++++++++++++++++++++//
                private Control_Control Control_Now; public Canges__ Control_Evant_Eqval, Control_Evant_Get_Image, Control_Evant_Cange_Value;
                public Even__ Control_Evant_Pages_Images_Now;
                public void Create_a_Control(My_Page Icon_, My_Page Back_, Details_Controls This_Details, Bitmap[] Images_7
                    , bool[] Set_Image, Color__ Col_Back, Color__ Col_1, Color__ Col_2, Color__ Col_Top, Color__ Col_Name, Color__ Col_Txt
                    , Color__ Col_Txt_Up, int__ Value_n, int__ Value_Min, int__ Value_Max)
                {
                    Control_Now = new Control_Control();
                    Control_Now.Create_It(this, Icon_, Back_, This_Details, Images_7, Set_Image, Col_Back, Col_1, Col_2, Col_Top, Col_Name
                        , Col_Txt, Col_Txt_Up, Value_n, Value_Max, Value_Min);
                    Control_Evant_Eqval = Control_Now.Evant_Eqval; Control_Evant_Get_Image = Control_Now.Evant_Get_Image;
                    Control_Evant_Cange_Value = Control_Now.Evant_Cange_Value;
                    Close_Controls = Control_Now.Icon_Clos.Mouse_Clicke_; Controls_Set_Name = Control_Now.Iam.Name_P.Evant_Set_Nam;
                    Control_Evant_Pages_Images_Now = Control_Now.Event_Pages_I;
                }
                public void Control_Set_Color() { Control_Now.Set_Color(); Control_Now.Set_Color__(); }
                public void Control_Set_Imags() { Control_Now.Set_Imags__(); }
                public void Control_Set_Name() { Control_Now.Set_Name_(); }
                public void Control_Sent_Event_Images_Now() { Control_Now.Sent_Event_Pages_I(); }
                public void Control_Set_Now_Images(Bitmap[] Pag_Image_7_Set) { Control_Now.Set_Now_Pages_I(Pag_Image_7_Set); }
                public int Control_Value_Set_Images() { return Control_Now.Value_Set_Images(); }
                public void Control_Set_Value(int Value) { Control_Now.Set_Value(Value); }
                public void Control_Set_Value_Fix(int Value) { Control_Now.Set_Value_Fix(Value); }
                //+++++++++++++++++++++++//
                private Control_NO_Control No_Control_Now; public Even__ No_Control_Evant_Page_Image_Now;
                public void Create_a_No_Control(My_Page Icon_, My_Page Back_, Details_Controls This_Details
                    , Color__ Col_Back, Color__ Col_1, Color__ Col_2, Color__ Col_Top, Color__ Col_Name, Color__ Col_Txt_Up)
                {
                    No_Control_Now = new Control_NO_Control();
                    No_Control_Now.Create_It(this, Icon_, Back_, This_Details, Col_Back, Col_1, Col_2, Col_Top, Col_Name, Col_Txt_Up);
                    Close_Controls = No_Control_Now.Icon_Clos.Mouse_Clicke_; Controls_Set_Name = No_Control_Now.Iam.Name_P.Evant_Set_Nam;
                    No_Control_Evant_Page_Image_Now = No_Control_Now.Event_Imags;
                }
                public void No_Control_Set_Color() { No_Control_Now.Set_Color(); No_Control_Now.Set_Color__(); }
                public void No_Control_Set_Imags() { No_Control_Now.Set_Imags__(); }
                public void No_Control_Set_Name() { No_Control_Now.Set_Name_(); }
                public void No_Control_Sent_Event_Images_Now() { No_Control_Now.Sent_Event_Imags(); }
                public void No_Control_Set_Now_Images(Bitmap Pag_Imag_Set) { No_Control_Now.Set_Now_Imags(Pag_Imag_Set); }
                //+++++++++++++++++++++++//
                private Control_Txt_WE Txt_WE_Now;
                public Canges__ Txt_WE_Evant_Set_Image, Txt_WE_Evant_HS_Left, Txt_WE_Evant_HS_Right, Txt_WE_Evant_HS_Move;
                public void Create_a_Txt_WE(My_Page Icon_, My_Page Back_, Details_Controls This_Details, Color__ Col_Back, Color__ Col_1
                    , Color__ Col_2, Color__ Col_Top, Color__ Col_Name, Color__ Col_Nmaish, Bitmap Left_I, Bitmap Right_I)
                {
                    Txt_WE_Now = new Control_Txt_WE();
                    Txt_WE_Now.Create_It(this, Icon_, Back_, This_Details, Col_Back, Col_1, Col_2, Col_Top, Col_Name, Col_Nmaish, Left_I, Right_I);
                    Close_Controls = Txt_WE_Now.Icon_Clos.Mouse_Clicke_; Txt_WE_Evant_Set_Image = Txt_WE_Now.Evant_Set_Image;
                    Txt_WE_Evant_HS_Left = Txt_WE_Now.HS_P.Left___.My_Click; Txt_WE_Evant_HS_Right = Txt_WE_Now.HS_P.Right___.My_Click;
                    Txt_WE_Evant_HS_Move = Txt_WE_Now.HS_P.HS___.Event_Sent; Controls_Set_Name = Txt_WE_Now.Iam.Name_P.Evant_Set_Nam;
                }
                public void Txt_WE_Set_Color() { Txt_WE_Now.Set_Color(); Txt_WE_Now.Set_Color__(); }
                public void Txt_WE_Set_Imags(Bitmap I) { Txt_WE_Now.Set_Imags__(I); }
                public void Txt_WE_Set_Name() { Txt_WE_Now.Set_Name_(); }
                public void Txt_WE_Sent_Evant() { Txt_WE_Now.Sent_Evant(); }
                public void Txt_WE_Font_Heght(int Heg) { Txt_WE_Now.Font_Heght(Heg); }
                public int Txt_WE_of_Control_Get(int X_Home, int X_End) { return Txt_WE_Now.HS_P.HS___.Get(X_Home, X_End); }
                public double Txt_WE_Control_Vlume_Double
                { set { Txt_WE_Now.HS_P.HS___.Vlume_Double = value; } get { return Txt_WE_Now.HS_P.HS___.Vlume_Double; } }
                //+++++++++++++++++++++++//
                private Control_Txt_NS Txt_NS_Now;
                public Canges__ Txt_NS_Evant_Set_Image, Txt_NS_Evant_HS_Left, Txt_NS_Evant_HS_Right, Txt_NS_Evant_HS_Move, Txt_NS_Event_Cange_Name;
                public void Create_a_Txt_NS(My_Page Icon_, My_Page Back_, Details_Controls This_Details, Color__ Col_Back, Color__ Col_1
                    , Color__ Col_2, Color__ Col_Top, Color__ Col_Name, Color__ Col_Nmaish, int__ Name_n)
                {
                    Txt_NS_Now = new Control_Txt_NS();
                    Txt_NS_Now.Create_It(this, Icon_, Back_, This_Details, Name_n, Col_Back, Col_1, Col_2, Col_Top, Col_Name, Col_Nmaish);
                    Close_Controls = Txt_NS_Now.Icon_Clos.Mouse_Clicke_; Txt_NS_Evant_Set_Image = Txt_NS_Now.Evant_Set_Image;
                    Txt_NS_Evant_HS_Left = Txt_NS_Now.HS_P.Left___.My_Click; Txt_NS_Evant_HS_Right = Txt_NS_Now.HS_P.Right___.My_Click;
                    Txt_NS_Evant_HS_Move = Txt_NS_Now.HS_P.HS___.Event_Sent; Txt_NS_Event_Cange_Name = Txt_NS_Now.Event_Cange_Name;
                    Controls_Set_Name = Txt_NS_Now.Iam.Name_P.Evant_Set_Nam;
                }
                public void Txt_NS_Set_Color() { Txt_NS_Now.Set_Color(); Txt_NS_Now.Set_Color__(); }
                public void Txt_NS_Set_Imags(Bitmap I) { Txt_NS_Now.Set_Imag__(I); }
                public Bitmap Txt_NS_Set_Names(Bitmap[] Name_s_Set) { return Txt_NS_Now.Set_Name_S_(Name_s_Set); }
                public void Txt_NS_Set_Name() { Txt_NS_Now.Set_Name_(); }
                public void Txt_NS_Sent_Evant() { Txt_NS_Now.Sent_Evant(); }
                public int Txt_NS_of_Control_Get(int X_Home, int X_End) { return Txt_NS_Now.HS_P.HS___.Get(X_Home, X_End); }
                public double Txt_NS_Control_Vlume_Double
                { set { Txt_NS_Now.HS_P.HS___.Vlume_Double = value; } get { return Txt_NS_Now.HS_P.HS___.Vlume_Double; } }
                //+++++++++++++++++++++++//
                private Control_Player Panel_Player_Now; public Canges__ Panel_Player_Evant_Play; public Even__ Panel_Player_Event_Fil_Nam;
                public void Create_a_Panel_Player(My_Page Icon_, My_Page Back_, Details_Controls This_Details, Color__ Col_Back, Color__ Col_1
                    , Color__ Col_2, Color__ Col_Top, Color__ Col_Name, Color__ Col_Icon_1, Color__ Col_Icon_2, Color__ Col_Txt_Up
                    , My_Player Player, int__ Fil_Name_n)
                {
                    Panel_Player_Now = new Control_Player();
                    Panel_Player_Now.Create_It(this, Icon_, Back_, This_Details, Col_Back, Col_1, Col_2, Col_Top, Col_Name, Col_Icon_1
                        , Col_Icon_2, Col_Txt_Up, Player, Fil_Name_n);
                    Close_Controls = Panel_Player_Now.Icon_Clos.Mouse_Clicke_; Panel_Player_Evant_Play = Panel_Player_Now.Play_.My_Clice;
                    Controls_Set_Name = Panel_Player_Now.Iam.Name_P.Evant_Set_Nam; Panel_Player_Event_Fil_Nam = Panel_Player_Now.Evan_Files_Name_S;
                }
                public void Panel_Player_Set_Color() { Panel_Player_Now.Set_Color(); Panel_Player_Now.Set_Color__(); }
                public void Panel_Player_Set_Files_Name_S(Bitmap[] Fil_Name_Set) { Panel_Player_Now.Set_Files_Name_S(Fil_Name_Set); }
                public void Panel_Player_Set_Name() { Panel_Player_Now.Set_Name_(); }
                public void Panel_Player_Sent_Event_Fil_Name() { Panel_Player_Now.Sent_Evan_Files_Name_S(); }
                public bool Panel_Player_Get_Play_ON() { return Panel_Player_Now.Play_.Get_Clice_ON(); }
                //---------------------------------------------------------------// Home s Create
                private class Home_Cover
                {
                    public My_Page Iam, Panel_Top, Panel_Fill, Top_Name_1, Top_Name_2, Fill_Left, Fill_Top, Fill_Right, Fill_Botom
                        , Fill_Control, Fill_Nmaish;
                    public My_Page B1, B2, B3, B4, B5, B6; public Home_Cover_Tab_0 Tab_0; public Home_Cover_Tab_1 Tab_1;
                    public Home_Cover_Tab_2 Tab_2;
                    public Home_Cover_Tab_3 Tab_3; public Home_Cover_Tab_4 Tab_4;
                    public Home_Cover(My_Page Iam_Set, bool Name_box_Create, bool Bak_Page)
                    {
                        Iam = Iam_Set; Panel_Top = new My_Page(); Panel_Fill = new My_Page(); Top_Name_1 = new My_Page(); Top_Name_2 = new My_Page();
                        Iam.Controls.Add(Panel_Fill); Iam.Controls.Add(Panel_Top); Panel_Top.Controls.Add(Top_Name_2);
                        Panel_Top.Controls.Add(Top_Name_1);
                        Panel_Top.Dock = DockStyle.Top; Panel_Fill.Dock = DockStyle.Fill; Top_Name_1.Dock = DockStyle.Left;
                        Top_Name_2.Dock = DockStyle.Left;
                        Fill_Left = new My_Page(); Fill_Top = new My_Page(); Fill_Right = new My_Page(); Fill_Botom = new My_Page();
                        Fill_Control = new My_Page(); Fill_Nmaish = new My_Page();
                        Panel_Fill.Controls.Add(Fill_Nmaish); Panel_Fill.Controls.Add(Fill_Control); Panel_Fill.Controls.Add(Fill_Right);
                        Panel_Fill.Controls.Add(Fill_Left); Panel_Fill.Controls.Add(Fill_Botom); Panel_Fill.Controls.Add(Fill_Top);
                        Fill_Top.Dock = DockStyle.Top; Fill_Botom.Dock = DockStyle.Bottom; Fill_Left.Dock = DockStyle.Left;
                        Fill_Right.Dock = DockStyle.Right; Fill_Control.Dock = DockStyle.Left; Fill_Nmaish.Dock = DockStyle.Fill;
                        B1 = new My_Page(); B2 = new My_Page(); B3 = new My_Page(); B4 = new My_Page(); B5 = new My_Page(); B6 = new My_Page();
                        Fill_Control.Controls.Add(B1); Fill_Control.Controls.Add(B2); Fill_Control.Controls.Add(B3); Fill_Control.Controls.Add(B4);
                        Fill_Control.Controls.Add(B5); Fill_Control.Controls.Add(B6);
                        Iam.MaximumSize = new Size(917, 14 + (45) * 7); Iam.MinimumSize = new Size(314, 52);
                        Panel_Top.Height = 45; Top_Name_1.Width = Top_Name_2.Width = 157;
                        Fill_Top.Height = Fill_Left.Width = Fill_Right.Width = Fill_Botom.Height = 7; Fill_Control.Width = 300;
                        B1.Size = B2.Size = B3.Size = B4.Size = B5.Size = new Size(300, 45); B6.Size = new Size(300, 45);
                        B1.Location = new Point(0, 0); B2.Location = new Point(0, B1.Height + B1.Top);
                        B3.Location = new Point(0, B2.Height + B2.Top); B4.Location = new Point(0, B3.Height + B3.Top);
                        B5.Location = new Point(0, B4.Height + B4.Top); B6.Location = new Point(0, B5.Height + B5.Top);
                        Iam.Size = new Size(Iam.MinimumSize.Width, Iam.MinimumSize.Height);
                        if (Bak_Page == false)
                        {
                            Tab_0 = new Home_Cover_Tab_0(); Fill_Nmaish.Controls.Add(Tab_0.Iam); Tab_0.Iam.Location = new Point(0, 500);
                            Tab_1 = new Home_Cover_Tab_1(Name_box_Create); Fill_Nmaish.Controls.Add(Tab_1.Iam); Tab_1.Iam.Location = new Point(0, 500);
                            Tab_2 = new Home_Cover_Tab_2(); Fill_Nmaish.Controls.Add(Tab_2.Iam); Tab_2.Iam.Location = new Point(0, 500);
                            Tab_3 = new Home_Cover_Tab_3(Name_box_Create); Fill_Nmaish.Controls.Add(Tab_3.Iam); Tab_3.Iam.Location = new Point(0, 500);
                            Tab_4 = new Home_Cover_Tab_4(); Fill_Nmaish.Controls.Add(Tab_4.Iam); Tab_4.Iam.Location = new Point(0, 500);
                        }
                    }
                }
                private class Home_Cover_Tab_0
                {
                    public My_Page Iam, B_Control, B_Quran, B_Tarjumhe, B_Tafsir, B_Player_Quran, B_Player_Tarjumhe;
                    public Home_Cover_Tab_0()
                    {
                        Iam = new My_Page(); B_Control = new My_Page(); B_Quran = new My_Page(); B_Tarjumhe = new My_Page(); B_Tafsir = new My_Page();
                        B_Player_Quran = new My_Page(); B_Player_Tarjumhe = new My_Page();
                        Iam.Size = new Size(603, 45 * 6); Iam.Controls.Add(B_Control); Iam.Controls.Add(B_Quran); Iam.Controls.Add(B_Tarjumhe);
                        Iam.Controls.Add(B_Tafsir); Iam.Controls.Add(B_Player_Quran); Iam.Controls.Add(B_Player_Tarjumhe);
                        B_Control.Size = B_Quran.Size = B_Tarjumhe.Size = B_Tafsir.Size = B_Player_Quran.Size = B_Player_Tarjumhe.Size
                            = new Size(300, 43);
                        B_Control.Location = new Point(1, 7); B_Quran.Location = new Point(1, 59); B_Tarjumhe.Location = new Point(1, 111);
                        B_Tafsir.Location = new Point(1, 163); B_Player_Quran.Location = new Point(1, 215);
                        B_Player_Tarjumhe.Location = new Point(302, 7);
                    }
                }
                private class Home_Cover_Tab_1_Cover
                {
                    public My_Page Iam, Name_, Name_Box, Nma_1, Nma_2;
                    public Home_Cover_Tab_1_Cover(bool Name_Box_Create)
                    {
                        Iam = new My_Page(); Name_ = new My_Page(); Nma_1 = new My_Page(); Nma_2 = new My_Page();
                        Iam.Controls.Add(Nma_2); Iam.Controls.Add(Nma_1); Iam.Controls.Add(Name_);
                        Name_.Dock = DockStyle.Top; Nma_1.Dock = DockStyle.Top; Nma_2.Dock = DockStyle.Fill; Name_.Height = 45; Nma_1.Height = 90;
                        if (Name_Box_Create == true)
                        {
                            Name_Box = new My_Page(); Name_.Controls.Add(Name_Box); Name_Box.Size = new Size(45, 45);
                            Name_Box.Location = new Point((Name_.Width / 2) - (Name_Box.Width / 2), 0); Name_Box.SizeMode = PictureBoxSizeMode.AutoSize;
                        }
                    }
                    public void Set_Name(Bitmap Name_I, Color c)
                    { Name_Box.Image = Name_I; Name_Box.Location = new Point((Name_.Width / 2) - (Name_Box.Width / 2), 0); Name_Box.BackColor = c; }
                    public void Set_Color(Color c) { Name_Box.BackColor = c; }
                }
                private class Home_Cover_Tab_1
                {
                    public My_Page Iam, Control__, Panel_Nmaish;
                    public Home_Cover_Tab_1_Cover Panel_Back_Color, Panel_Icon_Color, Panel_Name_Color, Panel_Txt_Color, Panel_Txt_Up_Color
                        , Panel_Texts_Color, Panel_Shafafiyat;
                    public Home_Cover_Tab_1(bool Name_box_Create)
                    {
                        Iam = new My_Page(); Control__ = new My_Page(); Panel_Nmaish = new My_Page();
                        Iam.Size = new Size(603, 45 * 6); Iam.Controls.Add(Control__); Iam.Controls.Add(Panel_Nmaish);
                        Control__.Dock = DockStyle.Bottom; Control__.Height = 25; Panel_Nmaish.Size = new Size(2108, (45 * 5) - 25);
                        Panel_Nmaish.Location = new Point(0, 0);
                        Panel_Back_Color = new Home_Cover_Tab_1_Cover(Name_box_Create); Panel_Shafafiyat = new Home_Cover_Tab_1_Cover(Name_box_Create);
                        Panel_Icon_Color = new Home_Cover_Tab_1_Cover(Name_box_Create); Panel_Name_Color = new Home_Cover_Tab_1_Cover(Name_box_Create);
                        Panel_Txt_Color = new Home_Cover_Tab_1_Cover(Name_box_Create); Panel_Txt_Up_Color = new Home_Cover_Tab_1_Cover(Name_box_Create);
                        Panel_Texts_Color = new Home_Cover_Tab_1_Cover(Name_box_Create);
                        Panel_Nmaish.Controls.Add(Panel_Back_Color.Iam); Panel_Nmaish.Controls.Add(Panel_Shafafiyat.Iam);
                        Panel_Nmaish.Controls.Add(Panel_Icon_Color.Iam); Panel_Nmaish.Controls.Add(Panel_Name_Color.Iam);
                        Panel_Nmaish.Controls.Add(Panel_Txt_Color.Iam); Panel_Nmaish.Controls.Add(Panel_Txt_Up_Color.Iam);
                        Panel_Nmaish.Controls.Add(Panel_Texts_Color.Iam);
                        Panel_Back_Color.Iam.Size = Panel_Icon_Color.Iam.Size = Panel_Name_Color.Iam.Size = Panel_Txt_Color.Iam.Size
                            = Panel_Txt_Up_Color.Iam.Size = new Size(300, 180);
                        Panel_Shafafiyat.Iam.Size = new Size(300, 105); Panel_Texts_Color.Iam.Size = new Size(300, 135);
                        Panel_Back_Color.Iam.Location = new Point(1, 27); Panel_Name_Color.Iam.Location = new Point(302, 27);
                        Panel_Icon_Color.Iam.Location = new Point(603, 27); Panel_Txt_Color.Iam.Location = new Point(904, 27);
                        Panel_Txt_Up_Color.Iam.Location = new Point(1205, 27); Panel_Texts_Color.Iam.Location = new Point(1506, 27);
                        Panel_Shafafiyat.Iam.Location = new Point(1807, 27); Panel_Shafafiyat.Nma_1.Height = 30;
                    }
                }
                private class Home_Cover_Tab_2
                {
                    public My_Page Iam, L_1, L_2, L_3, L_4;
                    public Home_Cover_Tab_2()
                    {
                        Iam = new My_Page(); L_1 = new My_Page(); L_2 = new My_Page(); L_3 = new My_Page(); L_4 = new My_Page();
                        Iam.Size = new Size(603, 45 * 6); Iam.Controls.Add(L_1); Iam.Controls.Add(L_2); Iam.Controls.Add(L_3); Iam.Controls.Add(L_4);
                        L_1.Size = L_2.Size = L_3.Size = L_4.Size = new Size(250, 45); L_1.Location = new Point(33, 65);
                        L_2.Location = new Point(317, 65); L_3.Location = new Point(33, 150); L_4.Location = new Point(317, 150);
                    }
                }
                private class Home_Cover_Tab_3
                {
                    public My_Page Iam, Font_1_Name, Font_2_Name, Font_1_Name_Box, Font_2_Name_Box, Font_1_Control, Font_2_Control;
                    public Home_Cover_Tab_3(bool Name_B)
                    {
                        Iam = new My_Page(); Iam.Size = new Size(603, 45 * 6);
                        Font_1_Control = new My_Page(); Iam.Controls.Add(Font_1_Control);
                        Font_2_Control = new My_Page(); Iam.Controls.Add(Font_2_Control);
                        Font_1_Control.Size = Font_2_Control.Size = new Size(300, 30);
                        Font_1_Control.Location = new Point(1, 135); Font_2_Control.Location = new Point(302, 135);
                        if (Name_B == true)
                        {
                            Font_1_Name = new My_Page(); Font_1_Name_Box = new My_Page();
                            Iam.Controls.Add(Font_1_Name); Font_1_Name.Controls.Add(Font_1_Name_Box);
                            Font_2_Name = new My_Page(); Font_2_Name_Box = new My_Page();
                            Iam.Controls.Add(Font_2_Name); Font_2_Name.Controls.Add(Font_2_Name_Box);
                            Font_1_Name_Box.SizeMode = PictureBoxSizeMode.AutoSize; Font_2_Name_Box.SizeMode = PictureBoxSizeMode.AutoSize;
                            Font_1_Name.Size = Font_2_Name.Size = new Size(300, 45);
                            Font_1_Name.Location = new Point(1, 85); Font_2_Name.Location = new Point(302, 85);
                        }
                    }
                    public void Set_Name(Bitmap Name_Font_1, Bitmap Name_Font_2, Color c)
                    {
                        Font_1_Name_Box.Image = Name_Font_1; Font_2_Name_Box.Image = Name_Font_2; Set_Color(c);
                        Font_1_Name_Box.Location = new Point((Font_1_Name.Width / 2) - (Font_1_Name_Box.Width / 2)
                            , (Font_1_Name.Height / 2) - (Font_1_Name_Box.Height / 2));
                        Font_2_Name_Box.Location = new Point((Font_2_Name.Width / 2) - (Font_2_Name_Box.Width / 2)
                               , (Font_2_Name.Height / 2) - (Font_2_Name_Box.Height / 2));
                    }
                    public void Set_Color(Color c) { Font_1_Name_Box.BackColor = Font_2_Name_Box.BackColor = c; }
                }
                private class Home_Cover_Tab_4
                {
                    public My_Page Iam, Control__, Nmaish;
                    public Home_Cover_Tab_4()
                    {
                        Iam = new My_Page(); Control__ = new My_Page(); Nmaish = new My_Page();
                        Iam.Size = new Size(603, 45 * 6); Iam.Controls.Add(Nmaish); Iam.Controls.Add(Control__);
                        Control__.Dock = DockStyle.Right; Nmaish.Dock = DockStyle.Fill; Control__.Width = 22;
                    }
                    public void Set_Image(Bitmap I, Color c) { Nmaish.Image = I; Nmaish.BackColor = c; }
                    public void Set_Color(Color c) { Nmaish.BackColor = c; }
                }
                private class Home_Panel
                {
                    Home_Cover Iam, Icon_, Back_;
                    public Create_Icon_Dinamic_Col_D Icon_Tab_0, Icon_Tab_1, Icon_Tab_2, Icon_Tab_3, Icon_Tab_4, Icon_Tab_5;
                    Base_Mouse_Move_For_Obj Move_1, Move_2, Move_3, Move_4; My_Page Nmad_Box;
                    public Create_Icon_Dinamic__ Icon_Dinamic_1, Icon_Dinamic_2, Icon_Dinamic_3, Icon_Dinamic_4, Icon_Dinamic_5, Icon_Dinamic_6;
                    public Home_Panel(My_Page Iam_Set, My_Page Icon_Set, My_Page Back_Set, Bitmap Icon_Quran_Set, Bitmap Name_Set, Bitmap Nmad_Set
                        , Color__ Back_Color_Set, Color__ Col_1_Set, Color__ Col_2_Set, Color__ Col_Top_Set, Color__ Col_1_Icon_Set
                        , Color__ Col_2_Icon_Set, Color__ Name_Col_Set, Color__ Txt_Col_Set, Color__ Txt_Up_Col_Set, Color__ Nmaish_Col_Set
                        , bool__ Dinamic_Color_Back_Set, bool__ Dinamic_Color_Name_Set, bool__ Dinamic_Color_Txt_Set, bool__ Dinamic_Color_Icon_Set
                        , int__ Language_n_Set, Bitmap[] Language_S_Name_Set)
                    {
                        Iam = new Home_Cover(Iam_Set, true, false); Icon_ = new Home_Cover(Icon_Set, false, false);
                        Back_ = new Home_Cover(Back_Set, false, true);
                        Back_Color = Back_Color_Set; Col_1 = Col_1_Set; Col_2 = Col_2_Set; Col_Top = Col_Top_Set; Language_n = Language_n_Set;
                        Col_1_Icon = Col_1_Icon_Set; Col_2_Icon = Col_2_Icon_Set; Name_Col = Name_Col_Set; Txt_Col = Txt_Col_Set;
                        Txt_Up_Col = Txt_Up_Col_Set; Nmaish_Col = Nmaish_Col_Set; Dinamic_Color_Back = Dinamic_Color_Back_Set;
                        Dinamic_Color_Name = Dinamic_Color_Name_Set; Dinamic_Color_Txt = Dinamic_Color_Txt_Set;
                        Dinamic_Color_Icon = Dinamic_Color_Icon_Set;
                        if (Dinamic_Color_Back.b == true)
                        {
                            Back_Color.c = Color_Back_Hadaf.c = Color_Randum(30, 130);
                            if (Min(Back_Color.c.R, Back_Color.c.G, Back_Color.c.B) < Back_Color.c.G)
                            {
                                Back_Color.c = Color.FromArgb(Back_Color.c.R
                                  , Min(Color_Back_Hadaf.c.R, Color_Back_Hadaf.c.G, Color_Back_Hadaf.c.B), Back_Color.c.B);
                            }
                            Col_1.c = Color.FromArgb((Back_Color.c.R) / 2, (Back_Color.c.G) / 2, (Back_Color.c.B) / 2);
                            Col_2.c = Color.FromArgb(Back_Color.c.R, Back_Color.c.G, Back_Color.c.B);
                            Col_Top.c = Color.FromArgb(Col_1.c.R + ((Col_2.c.R - Col_1.c.R) / 3), Col_1.c.G + ((Col_2.c.G - Col_1.c.G) / 3)
                                , Col_1.c.B + ((Col_2.c.B - Col_1.c.B) / 3));
                        }
                        if (Dinamic_Color_Name.b == true) { Name_Col.c = Color_Name_Hadaf.c = Color_Randum(100, 254); }
                        if (Dinamic_Color_Icon.b == true)
                        {
                            Col_2_Icon.c = Color_Icon_Hadaf.c = Color_Randum(100, 254);
                            Col_1_Icon.c = Color.FromArgb(Col_2_Icon.c.R / 2, Col_2_Icon.c.G / 2, Col_2_Icon.c.B / 2);
                        }
                        if (Dinamic_Color_Txt.b == true)
                        { Txt_Col.c = Color_Txt_Hadaf.c = Color_Randum(100, 254); Txt_Up_Col.c = Color_Txt_Up_Hadaf.c = Color_Randum(100, 254); }
                        F_X = 100; F_Y = (Screen.PrimaryScreen.Bounds.Height / 2) - 100;
                        new Set_Siz_Loc_To_Other(Iam.Iam, Icon_.Iam); new Set_Siz_Loc_To_Other(Icon_.Iam, Back_.Iam);
                        Icon_Tab_0 = new Create_Icon_Dinamic_Col_D(Iam.B1, Icon_.B1, Back_.B1, Back_Color, Col_1, Col_2);
                        Icon_Tab_1 = new Create_Icon_Dinamic_Col_D(Iam.B2, Icon_.B2, Back_.B2, Back_Color, Col_1, Col_2);
                        Icon_Tab_2 = new Create_Icon_Dinamic_Col_D(Iam.B3, Icon_.B3, Back_.B3, Back_Color, Col_1, Col_2);
                        Icon_Tab_3 = new Create_Icon_Dinamic_Col_D(Iam.B4, Icon_.B4, Back_.B4, Back_Color, Col_1, Col_2);
                        Icon_Tab_4 = new Create_Icon_Dinamic_Col_D(Iam.B5, Icon_.B5, Back_.B5, Back_Color, Col_1, Col_2);
                        Icon_Tab_5 = new Create_Icon_Dinamic_Col_D(Iam.B6, Icon_.B6, Back_.B6, Back_Color, Col_1, Col_2);
                        Iam.Top_Name_1.Width = Iam.Panel_Top.Height; Iam.Top_Name_1.Image = Icon_Quran_Set;
                        Iam.Top_Name_2.Dock = DockStyle.None; Iam.Top_Name_2.SizeMode = PictureBoxSizeMode.AutoSize;
                        Iam.Top_Name_2.Image = Name_Set;
                        Iam.Top_Name_2.Location = new Point(Iam.Panel_Top.Height + 2, 24 - (Iam.Top_Name_2.Height / 2));
                        Nmad_Box = new My_Page(); Nmad_Box.Size = new Size(90, 80); Iam.Panel_Top.Controls.Add(Nmad_Box);
                        Nmad_Box.Dock = DockStyle.Right; Nmad_Box.Image = Nmad_Set; Nmad_Box.Width = Nmad_Set.Width;
                        Back_.Top_Name_1.Width = 240 - Back_.Panel_Top.Height; Back_.Top_Name_2.Width = Back_.Panel_Top.Height;
                        Back_.Top_Name_1.BackColor = Back_.Top_Name_2.BackColor = Back_.Fill_Top.BackColor = Back_.Fill_Botom.BackColor
                            = Back_.Fill_Left.BackColor = Back_.Fill_Right.BackColor = Back_.Fill_Control.BackColor = Back_Color.c;
                        Icon_.Fill_Nmaish.BackColor = Col_1.c; Set_Image_Back_Top_Name_2();
                        Move_1 = new Base_Mouse_Move_For_Obj(Iam.Top_Name_1, Cursors.SizeAll); Move_1.Mouse_Move_Event += Move_1_Mouse;
                        Move_2 = new Base_Mouse_Move_For_Obj(Iam.Top_Name_2, Cursors.SizeAll); Move_2.Mouse_Move_Event += Move_2_Mouse;
                        Move_3 = new Base_Mouse_Move_For_Obj(Back_.Top_Name_1, Cursors.SizeAll); Move_3.Mouse_Move_Event += Move_3_Mouse;
                        Move_4 = new Base_Mouse_Move_For_Obj(Back_.Top_Name_2, Cursors.SizeAll); Move_4.Mouse_Move_Event += Move_4_Mouse;
                        Iam.Top_Name_1.DoubleClick += Top_Name_DoubleClick; Iam.Top_Name_2.DoubleClick += Top_Name_DoubleClick;
                        Back_.Top_Name_1.DoubleClick += Top_Name_DoubleClick; Back_.Top_Name_2.DoubleClick += Top_Name_DoubleClick; Icon_Tab_0.Key_ON();
                        Timer_Open = new Timer(); Timer_Open.Interval = 40; Timer_Open.Tick += Timer_Open_Tick;
                        Timer_Open_On = true; Timer_Open.Enabled = true;
                        Navasan = new Size(Iam.Iam.MaximumSize.Width - Iam.Iam.MinimumSize.Width
                            , Iam.Iam.MaximumSize.Height - Iam.Iam.MinimumSize.Height);
                        Timer_Name = new Timer(); Timer_Name.Interval = 250; Timer_Name.Tick += Timer_Name_Tick;
                        Timer_Name.Enabled = true; Nmad_Box.BackColor = Iam.Top_Name_2.BackColor = Color.FromArgb(a, b, c);
                        Timer_Color_On = new Timer(); Timer_Color_Set = new Timer();
                        Timer_Color_On.Interval = 420000; Timer_Color_Set.Interval = 40;
                        Timer_Color_On.Tick += Timer_Color_On_Tick; Timer_Color_Set.Tick += Timer_Color_Set_Tick;
                        Timer_Color_On.Enabled = (Dinamic_Color_Back.b == true | Dinamic_Color_Icon.b == true
                            | Dinamic_Color_Name.b == true | Dinamic_Color_Txt.b == true) ? true : false;
                        Timer_Color_Set.Enabled = false;
                        new Set_Siz_Loc_To_Other(Iam.Tab_0.Iam, Icon_.Tab_0.Iam);
                        new Set_Siz_Loc_To_Other(Iam.Tab_1.Iam, Icon_.Tab_1.Iam);
                        new Set_Siz_Loc_To_Other(Iam.Tab_2.Iam, Icon_.Tab_2.Iam);
                        new Set_Siz_Loc_To_Other(Iam.Tab_3.Iam, Icon_.Tab_3.Iam);
                        new Set_Siz_Loc_To_Other(Iam.Tab_4.Iam, Icon_.Tab_4.Iam);
                        Icon_Dinamic_1 = new Create_Icon_Dinamic__(Iam.Tab_0.B_Control, Icon_.Tab_0.B_Control, Col_1, Col_2
                            , Color.FromArgb(100, 255, 255), Name_Col);
                        Icon_Dinamic_2 = new Create_Icon_Dinamic__(Iam.Tab_0.B_Quran, Icon_.Tab_0.B_Quran, Col_1, Col_2
                            , Color.FromArgb(255, 100, 255), Name_Col);
                        Icon_Dinamic_3 = new Create_Icon_Dinamic__(Iam.Tab_0.B_Tarjumhe, Icon_.Tab_0.B_Tarjumhe, Col_1, Col_2
                            , Color.FromArgb(255, 255, 100), Name_Col);
                        Icon_Dinamic_4 = new Create_Icon_Dinamic__(Iam.Tab_0.B_Tafsir, Icon_.Tab_0.B_Tafsir, Col_1, Col_2
                            , Color.FromArgb(255, 130, 130), Name_Col);
                        Icon_Dinamic_5 = new Create_Icon_Dinamic__(Iam.Tab_0.B_Player_Quran, Icon_.Tab_0.B_Player_Quran
                            , Col_1, Col_2, Color.FromArgb(130, 130, 255), Name_Col);
                        Icon_Dinamic_6 = new Create_Icon_Dinamic__(Iam.Tab_0.B_Player_Tarjumhe, Icon_.Tab_0.B_Player_Tarjumhe
                            , Col_1, Col_2, Color.FromArgb(130, 255, 130), Name_Col);
                        Color_Back_Control = new Create_Icon_For_Color_(Iam.Tab_1.Panel_Back_Color.Nma_1, Icon_.Tab_1.Panel_Back_Color.Nma_1
                            , Back_Color, Col_1, Col_2);
                        Color_Name_Control = new Create_Icon_For_Color_(Iam.Tab_1.Panel_Name_Color.Nma_1, Icon_.Tab_1.Panel_Name_Color.Nma_1
                            , Name_Col, Col_1, Col_2);
                        Color_Icon_Control = new Create_Icon_For_Color_(Iam.Tab_1.Panel_Icon_Color.Nma_1, Icon_.Tab_1.Panel_Icon_Color.Nma_1
                            , Col_2_Icon, Col_1, Col_2);
                        Color_Txt_Control = new Create_Icon_For_Color_(Iam.Tab_1.Panel_Txt_Color.Nma_1, Icon_.Tab_1.Panel_Txt_Color.Nma_1
                            , Txt_Col, Col_1, Col_2);
                        Color_Txt_Up_Control = new Create_Icon_For_Color_(Iam.Tab_1.Panel_Txt_Up_Color.Nma_1, Icon_.Tab_1.Panel_Txt_Up_Color.Nma_1
                            , Txt_Up_Col, Col_1, Col_2);
                        Color_Nmaish_Control = new Create_Icon_For_Color_(Iam.Tab_1.Panel_Texts_Color.Nma_1, Icon_.Tab_1.Panel_Texts_Color.Nma_1
                            , Nmaish_Col, Col_1, Col_2);
                        Icon_Txt_Back = new Create_Icon_Txt__(Iam.Tab_1.Panel_Back_Color.Nma_2, Icon_.Tab_1.Panel_Back_Color.Nma_2
                            , Col_1, Col_2, Txt_Up_Col);
                        Icon_Txt_Name = new Create_Icon_Txt__(Iam.Tab_1.Panel_Name_Color.Nma_2, Icon_.Tab_1.Panel_Name_Color.Nma_2
                            , Col_1, Col_2, Txt_Up_Col);
                        Icon_Txt_Icon = new Create_Icon_Txt__(Iam.Tab_1.Panel_Icon_Color.Nma_2, Icon_.Tab_1.Panel_Icon_Color.Nma_2
                            , Col_1, Col_2, Txt_Up_Col);
                        Icon_Txt_Txt = new Create_Icon_Txt__(Iam.Tab_1.Panel_Txt_Color.Nma_2, Icon_.Tab_1.Panel_Txt_Color.Nma_2
                            , Col_1, Col_2, Txt_Up_Col);
                        Icon_Txt_Txt_Up = new Create_Icon_Txt__(Iam.Tab_1.Panel_Txt_Up_Color.Nma_2, Icon_.Tab_1.Panel_Txt_Up_Color.Nma_2
                            , Col_1, Col_2, Txt_Up_Col);
                        Opacity_Back_Control = new Base_HScrollBar(); Opacity_Back_Control.Create_It(Iam.Tab_1.Panel_Shafafiyat.Nma_1
                            , true, null, Icon_.Tab_1.Panel_Shafafiyat.Nma_1);
                        Opacity_Icon_Control = new Base_HScrollBar(); Opacity_Icon_Control.Create_It(Iam.Tab_1.Panel_Shafafiyat.Nma_2
                            , true, null, Icon_.Tab_1.Panel_Shafafiyat.Nma_2);
                        Iam.Tab_1.Panel_Shafafiyat.Nma_1.BackColor = Iam.Tab_1.Panel_Shafafiyat.Nma_2.BackColor = Color.FromArgb(250, 255, 255);
                        Opacity_Back_Color = new Base_Color_to_Color(); Opacity_Back_Color.Create_It(Icon_.Tab_1.Panel_Shafafiyat.Nma_1, Col_2, Col_1);
                        Opacity_Icon_Color = new Base_Color_to_Color(); Opacity_Icon_Color.Create_It(Icon_.Tab_1.Panel_Shafafiyat.Nma_2, Col_2, Col_1);
                        Opacity_Back_Color.Set_Object_Events(Iam.Tab_1.Panel_Shafafiyat.Nma_1);
                        Opacity_Icon_Color.Set_Object_Events(Iam.Tab_1.Panel_Shafafiyat.Nma_2);
                        Font_1_Control_Color = new Base_Color_to_Color(); Font_1_Control_Color.Create_It(Icon_.Tab_3.Font_1_Control, Col_2, Col_1);
                        Font_2_Control_Color = new Base_Color_to_Color(); Font_2_Control_Color.Create_It(Icon_.Tab_3.Font_2_Control, Col_2, Col_1);
                        Font_1_Control_Color.Set_Object_Events(Iam.Tab_3.Font_1_Control);
                        Font_2_Control_Color.Set_Object_Events(Iam.Tab_3.Font_2_Control);
                        Icon_Language[0] = new Create_Icon_Txt__(Iam.Tab_2.L_1, Icon_.Tab_2.L_1, Col_1, Col_2, Txt_Col);
                        Icon_Language[1] = new Create_Icon_Txt__(Iam.Tab_2.L_2, Icon_.Tab_2.L_2, Col_1, Col_2, Txt_Col);
                        Icon_Language[2] = new Create_Icon_Txt__(Iam.Tab_2.L_3, Icon_.Tab_2.L_3, Col_1, Col_2, Txt_Col);
                        Icon_Language[3] = new Create_Icon_Txt__(Iam.Tab_2.L_4, Icon_.Tab_2.L_4, Col_1, Col_2, Txt_Col);
                        Icon_Language[Language_n.i].Set_Now_Name_Color(Txt_Up_Col);
                        Icon_Language[0].Set_Name_(Language_S_Name_Set[0]); Icon_Language[1].Set_Name_(Language_S_Name_Set[1]);
                        Icon_Language[2].Set_Name_(Language_S_Name_Set[2]); Icon_Language[3].Set_Name_(Language_S_Name_Set[3]);
                        Tab_1_Control = new Base_HScrollBar(); Tab_1_Control.Create_It(Iam.Tab_1.Control__, true, null, Icon_.Tab_1.Control__);
                        Tab_4_Control = new Base_HScrollBar(); Tab_4_Control.Create_It(Iam.Tab_4.Control__, false, null, Icon_.Tab_4.Control__);
                        Tab_3_Font_1_Control = new Base_HScrollBar(); Tab_3_Font_1_Control.Create_It(Iam.Tab_3.Font_1_Control, true, null
                            , Icon_.Tab_3.Font_1_Control);
                        Tab_3_Font_2_Control = new Base_HScrollBar(); Tab_3_Font_2_Control.Create_It(Iam.Tab_3.Font_2_Control, true, null
                            , Icon_.Tab_3.Font_2_Control);
                        Iam.Tab_3.Font_1_Control.BackColor = Iam.Tab_3.Font_2_Control.BackColor = Name_Col.c;
                        Iam.Tab_1.Control__.BackColor = Iam.Tab_4.Control__.BackColor = Name_Col.c;
                        Tab_1_Color = new Base_BackColor(); Tab_1_Color.Create_It(Icon_.Tab_1.Control__, Col_1, Col_2, null, null);
                        Tab_4_Color = new Base_BackColor(); Tab_4_Color.Create_It(Icon_.Tab_4.Control__, Col_1, Col_2, null, null);
                        Tab_1_Color.Set_Object_Events(Iam.Tab_1.Control__); Tab_4_Color.Set_Object_Events(Iam.Tab_4.Control__);
                        ////////////////////////////////////////////////////////////
                        Icon_Tab_0.Mouse_Clicke_.C += Icon_Tab_0_Mouse_Clicke_C; Icon_Tab_1.Mouse_Clicke_.C += Icon_Tab_1_Mouse_Clicke_C;
                        Icon_Tab_2.Mouse_Clicke_.C += Icon_Tab_2_Mouse_Clicke_C; Icon_Tab_3.Mouse_Clicke_.C += Icon_Tab_3_Mouse_Clicke_C;
                        Icon_Tab_4.Mouse_Clicke_.C += Icon_Tab_4_Mouse_Clicke_C;
                        Color_Back_Control.Iam_Event.C += Color_Back_Control_Iam_Event; Color_Name_Control.Iam_Event.C += Color_Control_Iam_Event;
                        Color_Icon_Control.Iam_Event.C += Color_Control_Iam_Event; Color_Txt_Control.Iam_Event.C += Color_Control_Iam_Event;
                        Color_Txt_Up_Control.Iam_Event.C += Color_Control_Iam_Event; Color_Nmaish_Control.Iam_Event.C += Color_Control_Iam_Event;
                        Color_Icon_Control.Iam_Event.C += Color_Control_For_Col_Icon_1;
                        Icon_Txt_Back.Mouse_Clicke_.C += Icon_Txt_Back_Mouse_Clicke_; Icon_Txt_Name.Mouse_Clicke_.C += Icon_Txt_Name_Mouse_Clicke_;
                        Icon_Txt_Icon.Mouse_Clicke_.C += Icon_Txt_Icon_Mouse_Clicke_; Icon_Txt_Txt.Mouse_Clicke_.C += Icon_Txt_Txt_Mouse_Clicke_;
                        Icon_Txt_Txt_Up.Mouse_Clicke_.C += Icon_Txt_Txt_Mouse_Clicke_;
                        Icon_Language[0].Mouse_Clicke_.C += Icon_Language_1_Mouse_Clicke; Icon_Language[1].Mouse_Clicke_.C += Icon_Language_2_Mouse_Clicke;
                        Icon_Language[2].Mouse_Clicke_.C += Icon_Language_3_Mouse_Clicke; Icon_Language[3].Mouse_Clicke_.C += Icon_Language_4_Mouse_Clicke;
                        Tab_1_Control.Event_Sent.C += Tab_1_Control_Event_Sent; Tab_1_Control.Vlume_Double = 0;
                        new Set_Siz_Loc_To_Other(Iam.Tab_1.Panel_Nmaish, Icon_.Tab_1.Panel_Nmaish);
                    }
                    void Tab_1_Control_Event_Sent(My_Page P)
                    { Iam.Tab_1.Panel_Nmaish.Left = -Tab_1_Control.Get(0, Iam.Tab_1.Panel_Nmaish.Width - Iam.Tab_1.Iam.Width); }
                    int__ Language_n; public Canges__ Evant_Set_Names = new Canges__(), Evant_Set_Colors = new Canges__();
                    void Icon_Language_1_Mouse_Clicke(My_Page P) { if (Language_n.i != 0) { Language_n.i = 0; Set_Langueg(); } }
                    void Icon_Language_2_Mouse_Clicke(My_Page P) { if (Language_n.i != 1) { Language_n.i = 1; Set_Langueg(); } }
                    void Icon_Language_3_Mouse_Clicke(My_Page P) { if (Language_n.i != 2) { Language_n.i = 2; Set_Langueg(); } }
                    void Icon_Language_4_Mouse_Clicke(My_Page P) { if (Language_n.i != 3) { Language_n.i = 3; Set_Langueg(); } }
                    void Set_Langueg()
                    {
                        byte i; for (i = 0; i < Icon_Language.Length; i++) Icon_Language[i].Set_Now_Name_Color(Txt_Col);
                        Icon_Language[Language_n.i].Set_Now_Name_Color(Txt_Up_Col); if (Evant_Set_Names.C != null) Evant_Set_Names.C(Iam.Iam);
                    }
                    void Icon_Txt_Back_Mouse_Clicke_(My_Page P)
                    {
                        if (Dinamic_Color_Back.b == true)
                        {
                            Dinamic_Color_Back.b = false; Icon_Txt_Back.Set_Name_(Color_Control_Enable[0]);
                            Timer_Color_On.Enabled = (Dinamic_Color_Back.b == true | Dinamic_Color_Icon.b == true
                            | Dinamic_Color_Name.b == true | Dinamic_Color_Txt.b == true) ? true : false;
                        }
                        else { Dinamic_Color_Back.b = true; Icon_Txt_Back.Set_Name_(Color_Control_Enable[1]); Timer_Color_On.Enabled = true; }
                    }
                    void Icon_Txt_Name_Mouse_Clicke_(My_Page P)
                    {
                        if (Dinamic_Color_Name.b == true)
                        {
                            Dinamic_Color_Name.b = false; Icon_Txt_Name.Set_Name_(Color_Control_Enable[0]);
                            Timer_Color_On.Enabled = (Dinamic_Color_Back.b == true | Dinamic_Color_Icon.b == true
                            | Dinamic_Color_Name.b == true | Dinamic_Color_Txt.b == true) ? true : false;
                        }
                        else { Dinamic_Color_Name.b = true; Icon_Txt_Name.Set_Name_(Color_Control_Enable[1]); Timer_Color_On.Enabled = true; }
                    }
                    void Icon_Txt_Icon_Mouse_Clicke_(My_Page P)
                    {
                        if (Dinamic_Color_Icon.b == true)
                        {
                            Dinamic_Color_Icon.b = false; Icon_Txt_Icon.Set_Name_(Color_Control_Enable[0]);
                            Timer_Color_On.Enabled = (Dinamic_Color_Back.b == true | Dinamic_Color_Icon.b == true
                            | Dinamic_Color_Name.b == true | Dinamic_Color_Txt.b == true) ? true : false;
                        }
                        else { Dinamic_Color_Icon.b = true; Icon_Txt_Icon.Set_Name_(Color_Control_Enable[1]); Timer_Color_On.Enabled = true; }
                    }
                    void Icon_Txt_Txt_Mouse_Clicke_(My_Page P)
                    {
                        if (Dinamic_Color_Txt.b == true)
                        {
                            Dinamic_Color_Txt.b = false; Icon_Txt_Txt.Set_Name_(Color_Control_Enable[0]);
                            Icon_Txt_Txt_Up.Set_Name_(Color_Control_Enable[0]);
                            Timer_Color_On.Enabled = (Dinamic_Color_Back.b == true | Dinamic_Color_Icon.b == true
                            | Dinamic_Color_Name.b == true | Dinamic_Color_Txt.b == true) ? true : false;
                        }
                        else
                        {
                            Dinamic_Color_Txt.b = true; Icon_Txt_Txt.Set_Name_(Color_Control_Enable[1]);
                            Icon_Txt_Txt_Up.Set_Name_(Color_Control_Enable[1]); Timer_Color_On.Enabled = true;
                        }
                    }
                    void Color_Back_Control_Iam_Event(My_Page P)
                    {
                        Col_1.c = Color.FromArgb((Back_Color.c.R) / 2, (Back_Color.c.G) / 2, (Back_Color.c.B) / 2);
                        Col_2.c = Color.FromArgb(Back_Color.c.R, Back_Color.c.G, Back_Color.c.B);
                        Col_Top.c = Color.FromArgb(Col_1.c.R + ((Col_2.c.R - Col_1.c.R) / 3), Col_1.c.G + ((Col_2.c.G - Col_1.c.G) / 3)
                            , Col_1.c.B + ((Col_2.c.B - Col_1.c.B) / 3));
                        Set_Color();
                    }
                    void Color_Control_For_Col_Icon_1(My_Page P)
                    { Col_1_Icon.c = Color.FromArgb(Col_2_Icon.c.R / 2, Col_2_Icon.c.G / 2, Col_2_Icon.c.B / 2); }
                    void Color_Control_Iam_Event(My_Page P) { Set_Color(); }
                    Timer Timer_Color_On, Timer_Color_Set;
                    bool__ Dinamic_Color_Back, Dinamic_Color_Name, Dinamic_Color_Txt, Dinamic_Color_Icon;
                    Color__ Back_Color, Col_1, Col_2, Col_Top, Col_1_Icon, Col_2_Icon, Name_Col, Txt_Col, Txt_Up_Col, Nmaish_Col;
                    Create_Icon_For_Color_ Color_Back_Control, Color_Name_Control, Color_Icon_Control, Color_Txt_Control, Color_Txt_Up_Control
                        , Color_Nmaish_Control;
                    Create_Icon_Txt__ Icon_Txt_Back, Icon_Txt_Name, Icon_Txt_Icon, Icon_Txt_Txt, Icon_Txt_Txt_Up;
                    public Base_HScrollBar Opacity_Back_Control, Opacity_Icon_Control, Tab_1_Control, Tab_4_Control;
                    public Base_HScrollBar Tab_3_Font_1_Control, Tab_3_Font_2_Control;
                    Create_Icon_Txt__[] Icon_Language = new Create_Icon_Txt__[4];
                    Base_Color_to_Color Opacity_Back_Color, Opacity_Icon_Color, Font_1_Control_Color, Font_2_Control_Color;
                    Base_BackColor Tab_1_Color, Tab_4_Color;
                    Bitmap[] Color_Control_Enable;
                    public void Set_Names__(Bitmap Tab_0_Set, Bitmap Tab_1_Set, Bitmap Tab_2_Set, Bitmap Tab_3_Set, Bitmap Tab_4_Set, Bitmap Tab_5_Set
                        , Bitmap[] Color_Control_Enable_Set, Bitmap Tab_0_1, Bitmap Tab_0_2, Bitmap Tab_0_3, Bitmap Tab_0_4, Bitmap Tab_0_5
                        , Bitmap Tab_0_6, Bitmap Tab_1_Name_1, Bitmap Tab_1_Name_2, Bitmap Tab_1_Name_3, Bitmap Tab_1_Name_4, Bitmap Tab_1_Name_5
                        , Bitmap Tab_1_Name_6, Bitmap Tab_1_Name_7, Bitmap Font_1_Nam, Bitmap Font_2_Nam)
                    {
                        Icon_Tab_0.Set_Name_(Tab_0_Set); Icon_Tab_1.Set_Name_(Tab_1_Set); Icon_Tab_2.Set_Name_(Tab_2_Set);
                        Icon_Tab_3.Set_Name_(Tab_3_Set); Icon_Tab_4.Set_Name_(Tab_4_Set); Icon_Tab_5.Set_Name_(Tab_5_Set);
                        Color_Control_Enable = Color_Control_Enable_Set;
                        Icon_Dinamic_1.Set_Name_(Tab_0_1); Icon_Dinamic_2.Set_Name_(Tab_0_2); Icon_Dinamic_3.Set_Name_(Tab_0_3);
                        Icon_Dinamic_4.Set_Name_(Tab_0_4); Icon_Dinamic_5.Set_Name_(Tab_0_5); Icon_Dinamic_6.Set_Name_(Tab_0_6);
                        Iam.Tab_1.Panel_Back_Color.Set_Name(Tab_1_Name_1, Name_Col.c); Iam.Tab_1.Panel_Name_Color.Set_Name(Tab_1_Name_2, Name_Col.c);
                        Iam.Tab_1.Panel_Icon_Color.Set_Name(Tab_1_Name_3, Name_Col.c); Iam.Tab_1.Panel_Txt_Color.Set_Name(Tab_1_Name_4, Name_Col.c);
                        Iam.Tab_1.Panel_Txt_Up_Color.Set_Name(Tab_1_Name_5, Name_Col.c); Iam.Tab_1.Panel_Texts_Color.Set_Name(Tab_1_Name_6, Name_Col.c);
                        Iam.Tab_1.Panel_Shafafiyat.Set_Name(Tab_1_Name_7, Name_Col.c); Iam.Tab_3.Set_Name(Font_1_Nam, Font_2_Nam, Name_Col.c);
                        Icon_Txt_Back.Set_Name_(Color_Control_Enable_Set[(Dinamic_Color_Back.b == true) ? 1 : 0]);
                        Icon_Txt_Name.Set_Name_(Color_Control_Enable_Set[(Dinamic_Color_Name.b == true) ? 1 : 0]);
                        Icon_Txt_Icon.Set_Name_(Color_Control_Enable_Set[(Dinamic_Color_Icon.b == true) ? 1 : 0]);
                        Icon_Txt_Txt.Set_Name_(Color_Control_Enable_Set[(Dinamic_Color_Txt.b == true) ? 1 : 0]);
                        Icon_Txt_Txt_Up.Set_Name_(Color_Control_Enable_Set[(Dinamic_Color_Txt.b == true) ? 1 : 0]);
                    }
                    public void Set_Tab_4_Nmaish(Bitmap I) { Iam.Tab_4.Set_Image(I, Nmaish_Col.c); }
                    void Set_Color()
                    {
                        Back_.Top_Name_1.BackColor = Back_.Top_Name_2.BackColor = Back_.Fill_Top.BackColor = Back_.Fill_Botom.BackColor
                            = Back_.Fill_Left.BackColor = Back_.Fill_Right.BackColor = Back_.Fill_Control.BackColor = Back_Color.c;
                        Icon_.Fill_Nmaish.BackColor = Col_1.c; Icon_Tab_0.Set_Color(); Icon_Tab_0.Set_Color__();
                        Icon_Tab_1.Set_Color(); Icon_Tab_1.Set_Color__(); Icon_Tab_2.Set_Color(); Icon_Tab_2.Set_Color__(); Icon_Tab_3.Set_Color();
                        Icon_Tab_3.Set_Color__(); Icon_Tab_4.Set_Color(); Icon_Tab_4.Set_Color__(); Icon_Tab_5.Set_Color(); Icon_Tab_5.Set_Color__();
                        Icon_Dinamic_1.Set_Color__(); Icon_Dinamic_2.Set_Color__(); Icon_Dinamic_3.Set_Color__();
                        Icon_Dinamic_4.Set_Color__(); Icon_Dinamic_5.Set_Color__(); Icon_Dinamic_6.Set_Color__();
                        Icon_Txt_Back.Set_Color__(); Icon_Txt_Icon.Set_Color__(); Icon_Txt_Name.Set_Color__();
                        Icon_Txt_Txt.Set_Color__(); Icon_Txt_Txt_Up.Set_Color__();
                        Icon_Language[0].Set_Color__(); Icon_Language[1].Set_Color__(); Icon_Language[2].Set_Color__();
                        Icon_Language[3].Set_Color__();
                        Color_Back_Control.Set_Color__(); Color_Name_Control.Set_Color__(); Color_Icon_Control.Set_Color__();
                        Color_Txt_Control.Set_Color__(); Color_Txt_Up_Control.Set_Color__(); Color_Nmaish_Control.Set_Color__();
                        Opacity_Back_Color.Set_Color(); Opacity_Icon_Color.Set_Color(); Tab_1_Color.Color_Set(); Tab_4_Color.Color_Set();
                        Font_1_Control_Color.Set_Color(); Font_2_Control_Color.Set_Color();
                        Iam.Tab_1.Control__.BackColor = Iam.Tab_4.Control__.BackColor = Iam.Tab_1.Panel_Back_Color.Name_Box.BackColor
                            = Iam.Tab_1.Panel_Icon_Color.Name_Box.BackColor = Iam.Tab_1.Panel_Name_Color.Name_Box.BackColor
                            = Iam.Tab_1.Panel_Shafafiyat.Name_Box.BackColor = Iam.Tab_1.Panel_Texts_Color.Name_Box.BackColor
                            = Iam.Tab_1.Panel_Txt_Color.Name_Box.BackColor = Iam.Tab_1.Panel_Txt_Up_Color.Name_Box.BackColor
                            = Name_Col.c;
                        if (Evant_Set_Colors.C != null) Evant_Set_Colors.C(Iam.Iam); Iam.Tab_4.Set_Color(Nmaish_Col.c);
                        Iam.Tab_3.Set_Color(Name_Col.c);
                    }
                    void Timer_Color_On_Tick(object s, EventArgs e)
                    {
                        if (Dinamic_Color_Back.b == true)
                        {
                            Color_Back_Hadaf.c = Color_Randum(30, 130);
                            if (Min(Color_Back_Hadaf.c.R, Color_Back_Hadaf.c.G, Color_Back_Hadaf.c.B) < Color_Back_Hadaf.c.G)
                            {
                                Color_Back_Hadaf.c = Color.FromArgb(Color_Back_Hadaf.c.R
                                    , Min(Color_Back_Hadaf.c.R, Color_Back_Hadaf.c.G, Color_Back_Hadaf.c.B), Color_Back_Hadaf.c.B);
                            }
                        }
                        if (Dinamic_Color_Name.b == true) Color_Name_Hadaf.c = Color_Randum(100, 254);
                        if (Dinamic_Color_Icon.b == true) Color_Icon_Hadaf.c = Color_Randum(100, 254);
                        if (Dinamic_Color_Txt.b == true) Color_Txt_Hadaf.c = Color_Randum(100, 254);
                        if (Dinamic_Color_Txt.b == true) Color_Txt_Up_Hadaf.c = Color_Randum(100, 254);
                        Timer_Color_Set.Enabled = true;
                    }
                    void Timer_Color_Set_Tick(object s, EventArgs e)
                    {
                        if (Equale_Back_Col(Back_Color, Color_Back_Hadaf) == false)
                        {
                            Back_Color.c = Color.FromArgb(
                              (Color_Back_Hadaf.c.R == Back_Color.c.R) ?
                                       Color_Back_Hadaf.c.R : ((Color_Back_Hadaf.c.R > Back_Color.c.R) ? Back_Color.c.R + 1 : Back_Color.c.R - 1),
                              (Color_Back_Hadaf.c.G == Back_Color.c.G) ?
                                       Color_Back_Hadaf.c.G : ((Color_Back_Hadaf.c.G > Back_Color.c.G) ? Back_Color.c.G + 1 : Back_Color.c.G - 1),
                              (Color_Back_Hadaf.c.B == Back_Color.c.B) ?
                                       Color_Back_Hadaf.c.B : ((Color_Back_Hadaf.c.B > Back_Color.c.B) ? Back_Color.c.B + 1 : Back_Color.c.B - 1));
                            Col_1.c = Color.FromArgb((Back_Color.c.R) / 2, (Back_Color.c.G) / 2, (Back_Color.c.B) / 2);
                            Col_2.c = Color.FromArgb(Back_Color.c.R, Back_Color.c.G, Back_Color.c.B);
                            Col_Top.c = Color.FromArgb(Col_1.c.R + ((Col_2.c.R - Col_1.c.R) / 3), Col_1.c.G + ((Col_2.c.G - Col_1.c.G) / 3)
                                , Col_1.c.B + ((Col_2.c.B - Col_1.c.B) / 3));
                            if (Color_Back_Control != null) Color_Back_Control.Set_Color_To_Disp();
                        }
                        if (Equale_Back_Col(Name_Col, Color_Name_Hadaf) == false)
                        {
                            Name_Col.c = Color.FromArgb(
                              (Color_Name_Hadaf.c.R == Name_Col.c.R) ?
                                       Color_Name_Hadaf.c.R : ((Color_Name_Hadaf.c.R > Name_Col.c.R) ? Name_Col.c.R + 1 : Name_Col.c.R - 1),
                              (Color_Name_Hadaf.c.G == Name_Col.c.G) ?
                                       Color_Name_Hadaf.c.G : ((Color_Name_Hadaf.c.G > Name_Col.c.G) ? Name_Col.c.G + 1 : Name_Col.c.G - 1),
                              (Color_Name_Hadaf.c.B == Name_Col.c.B) ?
                                       Color_Name_Hadaf.c.B : ((Color_Name_Hadaf.c.B > Name_Col.c.B) ? Name_Col.c.B + 1 : Name_Col.c.B - 1));
                            if (Color_Back_Control != null) Color_Name_Control.Set_Color_To_Disp();
                        }
                        if (Equale_Back_Col(Col_2_Icon, Color_Icon_Hadaf) == false)
                        {
                            Col_2_Icon.c = Color.FromArgb(
                              (Color_Icon_Hadaf.c.R == Col_2_Icon.c.R) ?
                                       Color_Icon_Hadaf.c.R : ((Color_Icon_Hadaf.c.R > Col_2_Icon.c.R) ? Col_2_Icon.c.R + 1 : Col_2_Icon.c.R - 1),
                              (Color_Icon_Hadaf.c.G == Col_2_Icon.c.G) ?
                                       Color_Icon_Hadaf.c.G : ((Color_Icon_Hadaf.c.G > Col_2_Icon.c.G) ? Col_2_Icon.c.G + 1 : Col_2_Icon.c.G - 1),
                              (Color_Icon_Hadaf.c.B == Col_2_Icon.c.B) ?
                                       Color_Icon_Hadaf.c.B : ((Color_Icon_Hadaf.c.B > Col_2_Icon.c.B) ? Col_2_Icon.c.B + 1 : Col_2_Icon.c.B - 1));
                            Col_1_Icon.c = Color.FromArgb(Col_2_Icon.c.R / 2, Col_2_Icon.c.G / 2, Col_2_Icon.c.B / 2);
                            if (Color_Back_Control != null) Color_Icon_Control.Set_Color_To_Disp();
                        }
                        if (Equale_Back_Col(Txt_Col, Color_Txt_Hadaf) == false)
                        {
                            Txt_Col.c = Color.FromArgb(
                              (Color_Txt_Hadaf.c.R == Txt_Col.c.R) ?
                                       Color_Txt_Hadaf.c.R : ((Color_Txt_Hadaf.c.R > Txt_Col.c.R) ? Txt_Col.c.R + 1 : Txt_Col.c.R - 1),
                              (Color_Txt_Hadaf.c.G == Txt_Col.c.G) ?
                                       Color_Txt_Hadaf.c.G : ((Color_Txt_Hadaf.c.G > Txt_Col.c.G) ? Txt_Col.c.G + 1 : Txt_Col.c.G - 1),
                              (Color_Txt_Hadaf.c.B == Txt_Col.c.B) ?
                                       Color_Txt_Hadaf.c.B : ((Color_Txt_Hadaf.c.B > Txt_Col.c.B) ? Txt_Col.c.B + 1 : Txt_Col.c.B - 1));
                            if (Color_Back_Control != null) { Color_Txt_Control.Set_Color_To_Disp(); Color_Txt_Up_Control.Set_Color_To_Disp(); }
                        }
                        if (Equale_Back_Col(Txt_Up_Col, Color_Txt_Up_Hadaf) == false)
                        {
                            Txt_Up_Col.c = Color.FromArgb(
                              (Color_Txt_Up_Hadaf.c.R == Txt_Up_Col.c.R) ?
                                       Color_Txt_Up_Hadaf.c.R : ((Color_Txt_Up_Hadaf.c.R > Txt_Up_Col.c.R) ? Txt_Up_Col.c.R + 1 : Txt_Up_Col.c.R - 1),
                              (Color_Txt_Up_Hadaf.c.G == Txt_Up_Col.c.G) ?
                                       Color_Txt_Up_Hadaf.c.G : ((Color_Txt_Up_Hadaf.c.G > Txt_Up_Col.c.G) ? Txt_Up_Col.c.G + 1 : Txt_Up_Col.c.G - 1),
                              (Color_Txt_Up_Hadaf.c.B == Txt_Up_Col.c.B) ?
                                       Color_Txt_Up_Hadaf.c.B : ((Color_Txt_Up_Hadaf.c.B > Txt_Up_Col.c.B) ? Txt_Up_Col.c.B + 1 : Txt_Up_Col.c.B - 1));
                            if (Color_Back_Control != null) { Color_Txt_Control.Set_Color_To_Disp(); Color_Txt_Up_Control.Set_Color_To_Disp(); }
                        }
                        Set_Color();
                        if (Equale_Back_Col(Back_Color, Color_Back_Hadaf) == true & Equale_Back_Col(Name_Col, Color_Name_Hadaf) == true
                            & Equale_Back_Col(Col_2_Icon, Color_Icon_Hadaf) == true & Equale_Back_Col(Txt_Col, Color_Txt_Hadaf) == true
                            & Equale_Back_Col(Txt_Up_Col, Color_Txt_Up_Hadaf) == true)
                            Timer_Color_Set.Enabled = false;
                    }
                    bool Equale_Back_Col(Color__ C1, Color__ C2)
                    { if (C1.c.R == C2.c.R & C1.c.G == C2.c.G & C1.c.B == C2.c.B)return true; else return false; }
                    byte Max(byte R, byte G, byte B) { return (R > G) ? ((B > R) ? B : R) : ((B > G) ? B : G); }
                    byte Min(byte R, byte G, byte B) { return (R < G) ? ((B < R) ? B : R) : ((B < G) ? B : G); }
                    Random Rand = new Random();
                    Color__ Color_Back_Hadaf = new Color__(), Color_Name_Hadaf = new Color__(), Color_Icon_Hadaf = new Color__()
                        , Color_Txt_Hadaf = new Color__(), Color_Txt_Up_Hadaf = new Color__();
                    Color Color_Randum(byte Min_val, byte Max_val)
                    {
                        if (Max_val < 7) Max_val = 7; else if (Max_val > 254) Max_val = 254;
                        byte R = (byte)(5 + Min_val + Rand.Next(249 - Min_val)), G = (byte)(5 + Min_val + Rand.Next(249 - Min_val))
                            , B = (byte)(5 + Min_val + Rand.Next(249 - Min_val)); byte M = Max(R, G, B);
                        return Color.FromArgb((byte)((Max_val * R) / M), (byte)((Max_val * G) / M), (byte)((Max_val * B) / M));
                    }
                    Timer Timer_Name; byte i__ = 5; int g__ = -1;
                    void Timer_Name_Tick(object s, EventArgs e)
                    {
                        Get_ColorNow(); Iam.Top_Name_2.BackColor = Color.FromArgb(a, b, c);
                        i__ += (byte)g__; if (i__ < 3) g__ = -g__; else if (i__ > 4) g__ = -g__;
                        Nmad_Box.BackColor = Color.FromArgb((a * i__) / 5, (b * i__) / 5, (c * i__) / 5);
                    }
                    byte a = 255, b = 100, c = 100;
                    void Get_ColorNow()
                    {
                        if (a == 255) { if (c > 100) { c -= 5; } else if (b < 255) { b += 5; } else a -= 5; }
                        else if (b == 255) { if (a > 100) { a -= 5; } else if (c < 255) { c += 5; } else b -= 5; }
                        else if (c == 255) { if (b > 100) { b -= 5; } else if (a < 255) { a += 5; } else c -= 5; }
                    }
                    Timer Timer_Open; bool Timer_Open_On = false; Size Navasan; byte Tab_n = 0, Tab_n_Timer = 0;
                    void Timer_Open_Tick(object s, EventArgs e)
                    {
                        if (Timer_Open_On == true | Tab_n != Tab_n_Timer)
                        {
                            if (Iam.Iam.MaximumSize.Height > Iam.Iam.Height)
                            { Iam.Iam.Height += 11 + (int)(50 * Math.Sin((3.1415 * (Iam.Iam.Height - Iam.Iam.MinimumSize.Height)) / Navasan.Height)); }
                            else if (Tab_n != Tab_n_Timer)
                            {
                                if (Iam.Iam.Width > Iam.Iam.MinimumSize.Width)
                                {
                                    Iam.Iam.Width -= 21 + (int)(100 * Math.Sin((3.1415 * (Iam.Iam.Width - Iam.Iam.MinimumSize.Width))
                                        / Navasan.Width));
                                }
                                else { Tab_n_Timer = Tab_n; }
                            }
                            else
                            {
                                Iam.Tab_0.Iam.Top = (Tab_n_Timer == 0) ? 0 : 500; Iam.Tab_1.Iam.Top = (Tab_n_Timer == 1) ? 0 : 500;
                                Iam.Tab_2.Iam.Top = (Tab_n_Timer == 2) ? 0 : 500; Iam.Tab_3.Iam.Top = (Tab_n_Timer == 3) ? 0 : 500;
                                Iam.Tab_4.Iam.Top = (Tab_n_Timer == 4) ? 0 : 500;
                                if (Iam.Iam.Width < Iam.Iam.MaximumSize.Width)
                                { Iam.Iam.Width += 21 + (int)(100 * Math.Sin((3.1415 * (Iam.Iam.Width - Iam.Iam.MinimumSize.Width)) / Navasan.Width)); }
                                else { Timer_Open.Enabled = false; }
                            }
                        }
                        else
                        {
                            if (Iam.Iam.Width > Iam.Iam.MinimumSize.Width)
                            {
                                Iam.Iam.Width -= 21 + (int)(100 * Math.Sin((3.1415 * (Iam.Iam.Width - Iam.Iam.MinimumSize.Width))
                                    / Navasan.Width));
                            }
                            else if (Iam.Iam.MinimumSize.Height < Iam.Iam.Height)
                            {
                                Iam.Iam.Height -= 11 + (int)(50 * Math.Sin((3.1415 * (Iam.Iam.Height - Iam.Iam.MinimumSize.Height))
                                    / (Iam.Iam.MaximumSize.Height - Iam.Iam.MinimumSize.Height)));
                            }
                            else { Timer_Open.Enabled = false; }
                        }
                    }
                    void Icon_Tab_0_Mouse_Clicke_C(My_Page P) { Tab_n = 0; Set_Icon_Tab_On(); Icon_Tab_0.Key_ON(); Timer_Open.Enabled = true; }
                    void Icon_Tab_1_Mouse_Clicke_C(My_Page P) { Tab_n = 1; Set_Icon_Tab_On(); Icon_Tab_1.Key_ON(); Timer_Open.Enabled = true; }
                    void Icon_Tab_2_Mouse_Clicke_C(My_Page P) { Tab_n = 2; Set_Icon_Tab_On(); Icon_Tab_2.Key_ON(); Timer_Open.Enabled = true; }
                    void Icon_Tab_3_Mouse_Clicke_C(My_Page P) { Tab_n = 3; Set_Icon_Tab_On(); Icon_Tab_3.Key_ON(); Timer_Open.Enabled = true; }
                    void Icon_Tab_4_Mouse_Clicke_C(My_Page P) { Tab_n = 4; Set_Icon_Tab_On(); Icon_Tab_4.Key_ON(); Timer_Open.Enabled = true; }
                    void Set_Icon_Tab_On()
                    { Icon_Tab_0.Key_OFF(); Icon_Tab_1.Key_OFF(); Icon_Tab_2.Key_OFF(); Icon_Tab_3.Key_OFF(); Icon_Tab_4.Key_OFF(); }
                    public Point Get_Point() { return new Point(F_X, F_Y); }
                    public Canges__ Set_Location = new Canges__(); int F_X, F_Y;
                    void Top_Name_DoubleClick(object s, EventArgs e)
                    { if (Timer_Open_On == false) { Timer_Open_On = true; } else { Timer_Open_On = false; } Timer_Open.Enabled = true; }
                    void Move_1_Mouse(My_Page P)
                    { F_X += Move_1.Get_W(); F_Y += Move_1.Get_H(); if (Set_Location.C != null)Set_Location.C(Iam.Iam); }
                    void Move_2_Mouse(My_Page P)
                    { F_X += Move_2.Get_W(); F_Y += Move_2.Get_H(); if (Set_Location.C != null)Set_Location.C(Iam.Iam); }
                    void Move_3_Mouse(My_Page P)
                    { F_X += Move_3.Get_W(); F_Y += Move_3.Get_H(); if (Set_Location.C != null)Set_Location.C(Iam.Iam); }
                    void Move_4_Mouse(My_Page P)
                    { F_X += Move_4.Get_W(); F_Y += Move_4.Get_H(); if (Set_Location.C != null)Set_Location.C(Iam.Iam); }
                    void Set_Image_Back_Top_Name_2()
                    {
                        Bitmap I = new Bitmap(Back_.Panel_Top.Height, Back_.Panel_Top.Height); int i, j; Graphics.FromImage(I).Clear(Color.Black);
                        for (i = 0; i < I.Width; i++) for (j = i; j < I.Height; j++) I.SetPixel(i, j, Color.Transparent); Back_.Top_Name_2.Image = I;
                    }
                }
                //^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^// Get Home
                private Home_Panel Home_Panel_Now; public Canges__ Exit_Home;
                public Canges__ Home_Evant_Set_Colors, Home_Evant_Set_Names, Home_Set_Location;
                public Canges__ Home_Botom_1, Home_Botom_2, Home_Botom_3, Home_Botom_4, Home_Botom_5, Home_Botom_6;
                public Canges__ Home_Evant_Opacity_Back_Control, Home_Evant_Opacity_Icon_Control, Home_Evant_Tab_4;
                public Canges__ Home_Evant_Tab_3_Font_1, Home_Evant_Tab_3_Font_2;
                public void Create_a_Home_Panel(My_Page Icon_, My_Page Back_, Bitmap Icon_Quran, Bitmap Name_I, Bitmap Nmad_I, Color__ Col_Back
                    , Color__ Col_1, Color__ Col_2, Color__ Col_Top, Color__ Col_Icon_1, Color__ Col_Icon_2, Color__ Col_Name, Color__ Col_Txt, Color__ Col_Txt_Up
                    , Color__ Col_Nmaish, bool__ Dinamic_Color_Back, bool__ Dinamic_Color_Name, bool__ Dinamic_Color_Icon, bool__ Dinamic_Color_Txt
                    , int__ Language_n, Bitmap[] Language_S_Name)
                {
                    Home_Panel_Now = new Home_Panel(this, Icon_, Back_, Icon_Quran, Name_I, Nmad_I, Col_Back, Col_1, Col_2, Col_Top, Col_Icon_1, Col_Icon_2
                        , Col_Name, Col_Txt, Col_Txt_Up, Col_Nmaish, Dinamic_Color_Back, Dinamic_Color_Name, Dinamic_Color_Txt, Dinamic_Color_Icon
                        , Language_n, Language_S_Name);
                    Exit_Home = Home_Panel_Now.Icon_Tab_5.Mouse_Clicke_; Home_Set_Location = Home_Panel_Now.Set_Location;
                    Home_Evant_Set_Colors = Home_Panel_Now.Evant_Set_Colors; Home_Evant_Set_Names = Home_Panel_Now.Evant_Set_Names;
                    Home_Botom_1 = Home_Panel_Now.Icon_Dinamic_1.Mouse_Clicke_; Home_Botom_2 = Home_Panel_Now.Icon_Dinamic_2.Mouse_Clicke_;
                    Home_Botom_3 = Home_Panel_Now.Icon_Dinamic_3.Mouse_Clicke_; Home_Botom_4 = Home_Panel_Now.Icon_Dinamic_4.Mouse_Clicke_;
                    Home_Botom_5 = Home_Panel_Now.Icon_Dinamic_5.Mouse_Clicke_; Home_Botom_6 = Home_Panel_Now.Icon_Dinamic_6.Mouse_Clicke_;
                    Home_Evant_Opacity_Back_Control = Home_Panel_Now.Opacity_Back_Control.Event_Sent;
                    Home_Evant_Opacity_Icon_Control = Home_Panel_Now.Opacity_Icon_Control.Event_Sent;
                    Home_Evant_Tab_4 = Home_Panel_Now.Tab_4_Control.Event_Sent; Home_Panel_Now.Tab_4_Control.Vlume_Double = 0;
                    Home_Evant_Tab_3_Font_1 = Home_Panel_Now.Tab_3_Font_1_Control.Event_Sent;
                    Home_Evant_Tab_3_Font_2 = Home_Panel_Now.Tab_3_Font_2_Control.Event_Sent;
                }
                public double Home_Opacity_Back_Control_Vlume_Double
                { set { Home_Panel_Now.Opacity_Back_Control.Vlume_Double = value; } get { return Home_Panel_Now.Opacity_Back_Control.Vlume_Double; } }
                public double Home_Opacity_Icon_Control_Vlume_Double
                { set { Home_Panel_Now.Opacity_Icon_Control.Vlume_Double = value; } get { return Home_Panel_Now.Opacity_Icon_Control.Vlume_Double; } }
                public int Home_Tab_4_Control_Get(int Heg) { return Home_Panel_Now.Tab_4_Control.Get(0, Heg); }
                public void Home_Set_Tab_4_Nmaish(Bitmap I) { Home_Panel_Now.Set_Tab_4_Nmaish(I); }
                public int Home_Tab_3_Font_1_Get(int Heg) { return Home_Panel_Now.Tab_3_Font_1_Control.Get(0, Heg); }
                public double Home_Tab_3_Font_1_Set_Value
                { set { Home_Panel_Now.Tab_3_Font_1_Control.Vlume_Double = value; } get { return Home_Panel_Now.Tab_3_Font_1_Control.Vlume_Double; } }
                public int Home_Tab_3_Font_2_Get(int Heg) { return Home_Panel_Now.Tab_3_Font_2_Control.Get(0, Heg); }
                public double Home_Tab_3_Font_2_Set_Value
                { set { Home_Panel_Now.Tab_3_Font_2_Control.Vlume_Double = value; } get { return Home_Panel_Now.Tab_3_Font_2_Control.Vlume_Double; } }
                public Point Home_Get_Point() { return Home_Panel_Now.Get_Point(); }
                public void Home_Set_Names(Bitmap Tab_0, Bitmap Tab_1, Bitmap Tab_2, Bitmap Tab_3, Bitmap Tab_4, Bitmap Tab_5
                    , Bitmap[] Images_Control_Enable, Bitmap Tab_0_1, Bitmap Tab_0_2, Bitmap Tab_0_3, Bitmap Tab_0_4, Bitmap Tab_0_5, Bitmap Tab_0_6
                    , Bitmap Tab_1_Name_1, Bitmap Tab_1_Name_2, Bitmap Tab_1_Name_3, Bitmap Tab_1_Name_4, Bitmap Tab_1_Name_5, Bitmap Tab_1_Name_6
                    , Bitmap Tab_1_Name_7, Bitmap Font_1_Name, Bitmap Font_2_Name)
                {
                    Home_Panel_Now.Set_Names__(Tab_0, Tab_1, Tab_2, Tab_3, Tab_4, Tab_5, Images_Control_Enable, Tab_0_1, Tab_0_2, Tab_0_3, Tab_0_4, Tab_0_5
                        , Tab_0_6, Tab_1_Name_1, Tab_1_Name_2, Tab_1_Name_3, Tab_1_Name_4, Tab_1_Name_5, Tab_1_Name_6, Tab_1_Name_7
                        , Font_1_Name, Font_2_Name);
                }
            }
            public class My_Player : AxWMPLib.AxWindowsMediaPlayer
            {
                public My_Player()
                {
                    // 
                    // My_Player
                    // 
                    this.Cursor = System.Windows.Forms.Cursors.Arrow;
                    this.Visible = true;
                    this.Enabled = true;
                    this.Location = new System.Drawing.Point(0, 0);
                    this.Name = "My_Player";
                    this.Size = new System.Drawing.Size(0, 0);
                    this.TabIndex = 0;
                    this.MediaChange += new AxWMPLib._WMPOCXEvents_MediaChangeEventHandler(Player_MediaChange);
                }
                byte W = 0;
                public Canges Player_END; public string String_URL = "";
                public void Player_OFF() { this.URL = String_URL = ""; W = 0; }
                public void Player_ON() { if (this.URL != String_URL) this.URL = String_URL; }
                private void Player_MediaChange(object sender, AxWMPLib._WMPOCXEvents_MediaChangeEvent e)
                { if (this.URL != "") { W += 1; if (W >= 3) { W = 0; if (Player_END != null)Player_END(null); } } }
            }
            public class Form_Home : Form
            {
                public System.ComponentModel.IContainer components = null;
                protected override void Dispose(bool disposing)
                {
                    if (disposing && (components != null))
                    {
                        components.Dispose();
                    }
                    base.Dispose(disposing);
                }
                public Form_Home()
                {
                    this.components = new System.ComponentModel.Container();
                    System.ComponentModel.ComponentResourceManager resources =
                        new System.ComponentModel.ComponentResourceManager(typeof(My_Form));
                    ////////////////////////////////
                    Home = new My_Page();
                    ///////////////////////////////
                    this.SuspendLayout();
                    ////////////////////////////////
                    this.Controls.Add(Home); Home.Location = new Point(0, 0);
                    this.Size = Home.Size; Home.SizeChanged += Home_SizeChanged;
                    // 
                    // My_Form
                    // 
                    this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
                    this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
                    this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
                    this.ClientSize = new System.Drawing.Size(909, 496);
                    this.ControlBox = false;
                    this.Cursor = System.Windows.Forms.Cursors.Arrow;
                    this.ForeColor = System.Drawing.Color.Black;
                    this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                    this.MaximizeBox = false;
                    this.MinimizeBox = false;
                    this.Name = "My_Form";
                    this.Enabled = true; this.Visible = true;
                    this.ShowIcon = false; this.Opacity = 1;
                    this.ShowInTaskbar = false;
                    this.TopMost = true;
                    this.BackColor = System.Drawing.Color.Black;
                    this.TransparencyKey = System.Drawing.Color.Black;
                    this.WindowState = FormWindowState.Normal;
                    this.BackColorChanged += Form_Change;
                    this.EnabledChanged += Form_Change;
                    this.ResumeLayout(false);
                }
                public void Form_Change(object s, EventArgs e)
                {
                    this.BackColor = System.Drawing.Color.Black;
                    this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
                    this.Cursor = System.Windows.Forms.Cursors.Arrow;
                    this.ForeColor = System.Drawing.Color.Black;
                    this.Enabled = true; this.Visible = true;
                    this.TopMost = true;
                    this.TransparencyKey = System.Drawing.Color.Black;
                    this.WindowState = System.Windows.Forms.FormWindowState.Normal;
                }
                void Home_SizeChanged(object s, EventArgs e) { this.Size = Home.Size; }
                public My_Page Home;
            }
        }
        #endregion
    }
}