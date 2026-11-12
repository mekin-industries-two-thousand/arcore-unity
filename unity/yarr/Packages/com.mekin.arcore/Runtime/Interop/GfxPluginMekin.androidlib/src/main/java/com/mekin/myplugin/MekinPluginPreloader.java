package com.mekin.pluginloader;

import android.content.ContentProvider;
import android.content.ContentValues;
import android.database.Cursor;
import android.net.Uri;

public class MekinPluginPreloader extends ContentProvider {
    // static {
    //     System.loadLibrary("GfxPluginMekin");
    // }

    @Override
    public boolean onCreate() {
        return true;
    }

    @Override public Cursor query(Uri u, String[] p, String s, String[] sa, String so) { return null; }
    @Override public String getType(Uri u) { return null; }
    @Override public Uri insert(Uri u, ContentValues cv) { return null; }
    @Override public int delete(Uri u, String s, String[] sa) { return 0; }
    @Override public int update(Uri u, ContentValues cv, String s, String[] sa) { return 0; }
}