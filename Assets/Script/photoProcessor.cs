using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class photoProcessor : MonoBehaviour
{
    private void Awake() {
        RequestPermissionAsynchronously(NativeGallery.PermissionType.Read, NativeGallery.MediaType.Image);
    }

    private async void RequestPermissionAsynchronously( NativeGallery.PermissionType permissionType, NativeGallery.MediaType mediaTypes )
    {
        NativeGallery.Permission permission = await NativeGallery.RequestPermissionAsync( permissionType, mediaTypes );
        Debug.Log( "Permission result: " + permission );
    }
    
    public async Task<Texture2D> PickImage(int maxSize)
    {
        TaskCompletionSource<Texture2D> taskCompletionSource = new TaskCompletionSource<Texture2D>();

        NativeGallery.Permission permission = NativeGallery.GetImageFromGallery((path) =>
        {
            Debug.Log("Image path: " + path);
            if (path != null)
            {
                // Create Texture from selected image
                Texture2D texture = NativeGallery.LoadImageAtPath(path, -1, false, false);
                if (texture == null)
                {
                    Debug.Log("Couldn't load texture from " + path);
                    taskCompletionSource.SetResult(null);
                }
                else
                {
                    taskCompletionSource.SetResult(texture);
                }
            }
            else
            {
                taskCompletionSource.SetResult(null);
            }
        });

        Debug.Log("Permission result: " + permission);

        // Await the result from the callback
        Texture2D result = await taskCompletionSource.Task;

        if (result != null)
        {
            Debug.Log("Returning texture");
            return result;
        }
        else
        {
            Debug.Log("Returning null");
            return null;
        }
    }

}
