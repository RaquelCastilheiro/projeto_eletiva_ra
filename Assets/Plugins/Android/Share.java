package com.helionar;

import android.app.Activity;
import android.content.*;
import android.database.Cursor;
import android.database.MatrixCursor;
import android.net.Uri;
import android.os.ParcelFileDescriptor;
import android.provider.OpenableColumns;
import java.io.*;

// Only the specific diary PNG granted by the native chooser is readable.
public final class Share extends ContentProvider {
 public boolean onCreate(){return true;}
 private File resolve(Uri uri) throws FileNotFoundException {
    String name=uri.getLastPathSegment();
    if(name==null || !name.matches("Helion[0-9]{17}\\.png"))throw new FileNotFoundException();
    File base=getContext().getExternalFilesDir(null);
    if(base==null)throw new FileNotFoundException();
    File f=new File(base,name);
    if(!f.isFile())throw new FileNotFoundException();
    return f;
 }
 public ParcelFileDescriptor openFile(Uri uri,String mode)throws FileNotFoundException{
    if(!"r".equals(mode))throw new FileNotFoundException();
    return ParcelFileDescriptor.open(resolve(uri),ParcelFileDescriptor.MODE_READ_ONLY);
 }
 public String getType(Uri uri){return "image/png";}
 public Cursor query(Uri uri,String[] projection,String selection,String[] args,String order){
    String[] cols=projection!=null?projection:new String[]{OpenableColumns.DISPLAY_NAME,OpenableColumns.SIZE};
    MatrixCursor out=new MatrixCursor(cols);
    try{
        File f=resolve(uri);
        MatrixCursor.RowBuilder row=out.newRow();
        for(String c:cols){
            if(OpenableColumns.DISPLAY_NAME.equals(c))row.add(f.getName());
            else if(OpenableColumns.SIZE.equals(c))row.add(f.length());
            else row.add(null);
        }
    }catch(IOException ignored){}
    return out;
 }
 public int delete(Uri uri,String s,String[] a){return 0;}
 public int update(Uri uri,ContentValues v,String s,String[] a){return 0;}
 public Uri insert(Uri uri,ContentValues v){return null;}

 public static void send(Activity activity,String path){
    activity.runOnUiThread(()->{
        try{
            Uri photo=Uri.parse("content://"+activity.getPackageName()+".diary/"+new File(path).getName());
            Intent share=new Intent(Intent.ACTION_SEND).setType("image/png").putExtra(Intent.EXTRA_STREAM,photo);
            share.setClipData(ClipData.newUri(activity.getContentResolver(),"HELION",photo));
            share.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
            activity.startActivity(Intent.createChooser(share,"Enviar foto"));
        }catch(Exception error){android.widget.Toast.makeText(activity,"Não foi possível enviar. A foto continua no diário.",1).show();}
    });
 }
}