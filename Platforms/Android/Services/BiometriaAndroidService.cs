//using Android.Content;
//using Android.Hardware.Biometrics;
//using Android.OS;
//using Android.Runtime;
//using AndroidX.Core.Content;
//using AndroidX.Fragment.App;
//using Java.Lang;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System;
//using System.Diagnostics;
//using System.Threading.Tasks;
//using Android.App;
//using AndroidX.Biometric;
//using BiometricManager = AndroidX.Biometric.BiometricManager;
//using BiometricPrompt = AndroidX.Biometric.BiometricPrompt;

using Android.App;
using Android.Content;
using AndroidX.Biometric;
using AndroidX.Core.Content;
using AndroidX.Fragment.App;
using Java.Lang;
using MauiHybridBiometria2025.Interfaces;
using System.Threading.Tasks;
using Application = Android.App.Application;


namespace MauiHybridBiometria2025.Platforms.Android.Services;

public class BiometriaService : IBiometriaService
{

    public bool PodeAutenticar()
    {
        var manager = BiometricManager.From(Application.Context);
        var can = manager.CanAuthenticate(
            BiometricManager.Authenticators.BiometricStrong |
            BiometricManager.Authenticators.BiometricWeak |
            BiometricManager.Authenticators.DeviceCredential);

        return can == BiometricManager.BiometricSuccess;
    }

    public Task<bool> AutenticarAsync(string titulo = "Autenticação", string descricao = "Confirme sua identidade")
    {
        var tcs = new TaskCompletionSource<bool>();

        var activity = Platform.CurrentActivity as FragmentActivity;
        if (activity == null)
        {
            tcs.TrySetResult(false);
            return tcs.Task;
        }

        var executor = ContextCompat.GetMainExecutor(activity);

        //var promptInfo = new BiometricPrompt.PromptInfo.Builder()
        //    .SetTitle(titulo)
        //    .SetSubtitle(descricao)
        //    .SetNegativeButtonText("Cancelar")
        //    .Build();

        var promptInfo = new BiometricPrompt.PromptInfo.Builder()
    .SetTitle(titulo)
    .SetSubtitle(descricao)
    .SetAllowedAuthenticators(
        BiometricManager.Authenticators.BiometricStrong |
        BiometricManager.Authenticators.BiometricWeak |
        BiometricManager.Authenticators.DeviceCredential)
    .Build();

        var biometricPrompt = new BiometricPrompt(
            activity,
            executor,
            new BiometricCallback(tcs));

        biometricPrompt.Authenticate(promptInfo);

        return tcs.Task;
    }

    private class BiometricCallback : BiometricPrompt.AuthenticationCallback
    {
        private readonly TaskCompletionSource<bool> _tcs;

        public BiometricCallback(TaskCompletionSource<bool> tcs)
        {
            _tcs = tcs;
        }

        public override void OnAuthenticationSucceeded(BiometricPrompt.AuthenticationResult result)
        {
            base.OnAuthenticationSucceeded(result);
            _tcs.TrySetResult(true);
        }

        public override void OnAuthenticationFailed()
        {
            base.OnAuthenticationFailed();
            _tcs.TrySetResult(false);
        }

        public override void OnAuthenticationError(int errorCode, ICharSequence errString)
        {
            base.OnAuthenticationError(errorCode, errString);
            _tcs.TrySetResult(false);
        }
    }
}

