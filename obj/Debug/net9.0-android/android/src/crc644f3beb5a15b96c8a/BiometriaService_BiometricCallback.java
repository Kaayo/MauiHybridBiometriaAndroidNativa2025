package crc644f3beb5a15b96c8a;


public class BiometriaService_BiometricCallback
	extends androidx.biometric.BiometricPrompt.AuthenticationCallback
	implements
		mono.android.IGCUserPeer
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"n_onAuthenticationSucceeded:(Landroidx/biometric/BiometricPrompt$AuthenticationResult;)V:GetOnAuthenticationSucceeded_Landroidx_biometric_BiometricPrompt_AuthenticationResult_Handler\n" +
			"n_onAuthenticationFailed:()V:GetOnAuthenticationFailedHandler\n" +
			"n_onAuthenticationError:(ILjava/lang/CharSequence;)V:GetOnAuthenticationError_ILjava_lang_CharSequence_Handler\n" +
			"";
		mono.android.Runtime.register ("MauiHybridBiometria2025.Platforms.Android.Services.BiometriaService+BiometricCallback, MauiHybridBiometria2025", BiometriaService_BiometricCallback.class, __md_methods);
	}

	public BiometriaService_BiometricCallback ()
	{
		super ();
		if (getClass () == BiometriaService_BiometricCallback.class) {
			mono.android.TypeManager.Activate ("MauiHybridBiometria2025.Platforms.Android.Services.BiometriaService+BiometricCallback, MauiHybridBiometria2025", "", this, new java.lang.Object[] {  });
		}
	}

	public void onAuthenticationSucceeded (androidx.biometric.BiometricPrompt.AuthenticationResult p0)
	{
		n_onAuthenticationSucceeded (p0);
	}

	private native void n_onAuthenticationSucceeded (androidx.biometric.BiometricPrompt.AuthenticationResult p0);

	public void onAuthenticationFailed ()
	{
		n_onAuthenticationFailed ();
	}

	private native void n_onAuthenticationFailed ();

	public void onAuthenticationError (int p0, java.lang.CharSequence p1)
	{
		n_onAuthenticationError (p0, p1);
	}

	private native void n_onAuthenticationError (int p0, java.lang.CharSequence p1);

	private java.util.ArrayList refList;
	public void monodroidAddReference (java.lang.Object obj)
	{
		if (refList == null)
			refList = new java.util.ArrayList ();
		refList.add (obj);
	}

	public void monodroidClearReferences ()
	{
		if (refList != null)
			refList.clear ();
	}
}
