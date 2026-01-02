using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BEATWSSecure
{
    class TestBindings
    {


        //private static Binding GetTokenServiceBinding()
        //{
        //    AsymmetricSecurityBindingElement abe = (AsymmetricSecurityBindingElement)SecurityBindingElement.   CreateMutualCertificateBindingElement(MessageSecurityVersion.        WSSecurity10WSTrustFebruary2005WSSecureConversationFebruary2005WSSecurityPolicy11BasicSecurityProfile10);

        //    abe.SetKeyDerivation(false);

        //    X509SecurityTokenParameters istp =
        //       abe.InitiatorTokenParameters as X509SecurityTokenParameters;
        //    if (istp != null)
        //    {
        //        istp.X509ReferenceStyle =
        //        X509KeyIdentifierClauseType.IssuerSerial;
        //    }
        //    X509SecurityTokenParameters rstp =
        //    abe.RecipientTokenParameters as X509SecurityTokenParameters;
        //    if (rstp != null)
        //    {
        //        rstp.X509ReferenceStyle =
        //        X509KeyIdentifierClauseType.IssuerSerial;
        //    }

        //    HttpTransportBindingElement transport =
        //        new HttpTransportBindingElement();

        //    return new CustomBinding(abe, transport);
        //}

        //private static Binding GetTokenServiceBinding2()
        //{
        //    //WSSecurity10WSTrustFebruary2005WSSecureConversationFebruary2005WSSecurityPolicy11BasicSecurityProfile10

        //    //WSSecurity11WSTrust13WSSecureConversation13WSSecurityPolicy12BasicSecurityProfile10
        //    //WSSecurity11WSTrustFebruary2005WSSecureConversationFebruary2005WSSecurityPolicy11
        //    //WSSecurity11WSTrust13WSSecureConversation13WSSecurityPolicy12
        //    //WSSecurity11WSTrustFebruary2005WSSecureConversationFebruary2005WSSecurityPolicy11BasicSecurityProfile10
        //    //AsymmetricSecurityBindingElement abe = (AsymmetricSecurityBindingElement)SecurityBindingElement.CreateMutualCertificateBindingElement(MessageSecurityVersion.WSSecurity10WSTrust13WSSecureConversation13WSSecurityPolicy12BasicSecurityProfile10);

        //    AsymmetricSecurityBindingElement abe =
        //        (AsymmetricSecurityBindingElement)SecurityBindingElement.
        //        CreateMutualCertificateBindingElement(
        //        MessageSecurityVersion.
        //        WSSecurity10WSTrustFebruary2005WSSecureConversationFebruary2005WSSecurityPolicy11BasicSecurityProfile10);

        //    //abe.SetKeyDerivation(false);

        //    X509SecurityTokenParameters istp =
        //       abe.InitiatorTokenParameters as X509SecurityTokenParameters;
        //    if (istp != null)
        //    {
        //        istp.InclusionMode = SecurityTokenInclusionMode.Never;
        //        //istp.RequireDerivedKeys = true;
        //        //istp.X509ReferenceStyle = X509KeyIdentifierClauseType.Thumbprint;
        //        istp.X509ReferenceStyle = X509KeyIdentifierClauseType.Thumbprint;//.IssuerSerial; //Thumbprint
        //    }
        //    X509SecurityTokenParameters rstp =
        //    abe.RecipientTokenParameters as X509SecurityTokenParameters;
        //    if (rstp != null)
        //    {
        //        rstp.InclusionMode = SecurityTokenInclusionMode.Never;
        //        //rstp.RequireDerivedKeys = true;
        //        //rstp.X509ReferenceStyle = X509KeyIdentifierClauseType.Thumbprint;
        //        istp.X509ReferenceStyle = X509KeyIdentifierClauseType.Thumbprint;//.IssuerSerial; //Thumbprint
        //    }
        //    ////////////////////////////////////////////////////////////////////////////////////////////////
        //    // Con X509ReferenceStyle=IssuerSerial/Any:
        //    // *** V-RETI (IssuerSerial): Exception: Message security verification failed. Inner Exception: Cannot read KeyIdentifierClause from element 'KeyIdentifier' with namespace 'http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd'.  Custom KeyIdentifierClauses require custom SecurityTokenSerializers, please refer to the SDK for examples.
        //    // *** V-RETI (Any): 
        //    // *** DEVAL: Impossibile completare il controllo Identity per il messaggio in uscita. L'endpoint remoto non ha fornito un'attestazione Domain Name System (DNS) e non ha pertanto soddisfatto l'identità DNS 'Deval s.p.a.'. Ciò potrebbe essere causato dalla mancanza del nome DNS o CN nel nome distinto del certificato X.509 dell'endpoint remoto.
        //    // Con X509ReferenceStyle=Thumbprint
        //    // *** V-RETI: Exception: The 'CustomBinding','http://tempuri.org/' binding for the 'GetSecurityTokenPortType','http://uup.enel.com/getsecuritytoken/1.0' contract is configured with a security version that does not support external references to X.509 tokens using the certificate's thumbprint value. Use 'WSSecurity11' or higher as the security version for the binding.           InnerException:
        //    // *** DEVAL: Il binding 'CustomBinding','http://tempuri.org/' per il contratto 'GetSecurityTokenPortType','http://uup.enel.com/getsecuritytoken/1.0' è configurato per una versione di sicurezza che non supporta riferimenti esterni ai token X.509 che utilizzano il valore dell'identificazione digitale del certificato. Utilizzare 'WSSecurity11' o successiva come versione di sicurezza per il binding.
        //    ////////////////////////////////////////////////////////////////////////////////////////////////

        //    //abe.EndpointSupportingTokenParameters.SignedEncrypted.Add(new CreditCardTokenParameters());

        //    //abe.MessageProtectionOrder = MessageProtectionOrder.SignBeforeEncrypt; // SignBeforeEncryptAndEncryptSignature; // SignBeforeEncrypt;

        //    abe.SecurityHeaderLayout = SecurityHeaderLayout.Strict;
        //    //abe.EnableUnsecuredResponse = false; // true
        //    //abe.IncludeTimestamp = true;
        //    //abe.LocalClientSettings.TimestampValidityDuration = new TimeSpan(1, 0, 0);
        //    //abe.SetKeyDerivation(true);
        //    abe.DefaultAlgorithmSuite = SecurityAlgorithmSuite.TripleDesRsa15; // Basic128Rsa15;

        //    CustomBinding binding = new CustomBinding();

        //    binding.Elements.Clear();
        //    binding.Elements.Add(abe);
        //    binding.Elements.Add(new TextMessageEncodingBindingElement(MessageVersion.Soap11, Encoding.UTF8));
        //    binding.Elements.Add(new HttpTransportBindingElement());

        //    HttpTransportBindingElement transport = new HttpTransportBindingElement();

        //    return new CustomBinding(abe, transport);
        //}

        //private static Binding GetTokenServiceBinding3()
        //{
        //    AsymmetricSecurityBindingElement abe =
        //        (AsymmetricSecurityBindingElement)SecurityBindingElement.
        //        CreateMutualCertificateBindingElement(
        //        MessageSecurityVersion.
        //        WSSecurity10WSTrustFebruary2005WSSecureConversationFebruary2005WSSecurityPolicy11BasicSecurityProfile10);

        //    //abe.SetKeyDerivation(false);

        //    X509SecurityTokenParameters istp =
        //       abe.InitiatorTokenParameters as X509SecurityTokenParameters;
        //    if (istp != null)
        //    {
        //        istp.InclusionMode = SecurityTokenInclusionMode.Never;
        //        //istp.RequireDerivedKeys = true;
        //        //istp.X509ReferenceStyle = X509KeyIdentifierClauseType.Thumbprint;
        //        istp.X509ReferenceStyle = X509KeyIdentifierClauseType.IssuerSerial;//.IssuerSerial; //Thumbprint
        //    }
        //    X509SecurityTokenParameters rstp =
        //    abe.RecipientTokenParameters as X509SecurityTokenParameters;
        //    if (rstp != null)
        //    {
        //        rstp.InclusionMode = SecurityTokenInclusionMode.Never;
        //        //rstp.RequireDerivedKeys = true;
        //        //rstp.X509ReferenceStyle = X509KeyIdentifierClauseType.Thumbprint;
        //        istp.X509ReferenceStyle = X509KeyIdentifierClauseType.IssuerSerial;//.IssuerSerial; //Thumbprint
        //    }
        //    ////////////////////////////////////////////////////////////////////////////////////////////////
        //    /////////////////////////// Con X509ReferenceStyle=IssuerSerial/Any:
        //    // *** V-RETI con UserPIN "aUIVZQljetiaF+0fTPWb4O/U9e9DeSQXrJ2fvCYQGg3J65fQl/T7zpu0gYWxKQM9": Exception: An invalid security token was provided (Bad TokenType "") Inner Exception:
        //    // *** V-RETI con UserPIN "r0b3rT0m1ch3L5": come sopra

        //    // *** DEVAL con cert in GetToken\DEVAL\Test e HTTPS: Schema URI fornito 'https' non valido. Previsto 'http'
        //    // *** DEVAL con cert in GetToken\DEVAL\Test e HTTP: Errore durante la ricezione della risposta HTTP a http://beatsuite-qual.devalspa.com/SBBServicesWeb/services/GetSecurityTokenService. È possibile che il binding dell'endpoint del servizio non utilizzi il protocollo HTTP o che un contesto di richiesta HTTP sia stato interrotto dal server (probabilmente a causa dell'arresto del server). Per ulteriori informazioni, vedere i registri del server. Inner Exception: Connessione sottostante chiusa: Errore imprevisto durante un'operazione di ricezione..
        //    // *** DEVAL con cert in GetToken\DEVAL\Test, https nella URL: Exception: Schema URI fornito 'https' non valido. Previsto 'http'.
        //    // *** DEVAL con cert in GetToken\DEVAL: Impossibile completare il controllo Identity per il messaggio in uscita. L'endpoint remoto non ha fornito un'attestazione Domain Name System (DNS) e non ha pertanto soddisfatto l'identità DNS 'Deval s.p.a.'. Ciò potrebbe essere causato dalla mancanza del nome DNS o CN nel nome distinto del certificato X.509 dell'endpoint remoto.

        //    ///////////////////////////// Con X509ReferenceStyle=Thumbprint
        //    // *** V-RETI: Exception: The 'CustomBinding','http://tempuri.org/' binding for the 'GetSecurityTokenPortType','http://uup.enel.com/getsecuritytoken/1.0' contract is configured with a security version that does not support external references to X.509 tokens using the certificate's thumbprint value. Use 'WSSecurity11' or higher as the security version for the binding.           InnerException:
        //    // *** DEVAL: Il binding 'CustomBinding','http://tempuri.org/' per il contratto 'GetSecurityTokenPortType','http://uup.enel.com/getsecuritytoken/1.0' è configurato per una versione di sicurezza che non supporta riferimenti esterni ai token X.509 che utilizzano il valore dell'identificazione digitale del certificato. Utilizzare 'WSSecurity11' o successiva come versione di sicurezza per il binding.
        //    ////////////////////////////////////////////////////////////////////////////////////////////////

        //    //abe.EndpointSupportingTokenParameters.SignedEncrypted.Add(new CreditCardTokenParameters());

        //    abe.MessageProtectionOrder = MessageProtectionOrder.SignBeforeEncrypt; // SignBeforeEncryptAndEncryptSignature; // SignBeforeEncrypt; // EncryptBeforeSign

        //    abe.SecurityHeaderLayout = SecurityHeaderLayout.Strict;
        //    abe.EnableUnsecuredResponse = true;
        //    abe.IncludeTimestamp = true;
        //    abe.LocalClientSettings.TimestampValidityDuration = new TimeSpan(1, 0, 0);
        //    abe.SetKeyDerivation(false);
        //    abe.DefaultAlgorithmSuite = SecurityAlgorithmSuite.TripleDesRsa15; // Basic128Rsa15;

        //    CustomBinding binding = new CustomBinding();

        //    binding.Elements.Clear();
        //    binding.Elements.Add(abe);
        //    binding.Elements.Add(new TextMessageEncodingBindingElement(MessageVersion.Soap11, Encoding.UTF8));
        //    binding.Elements.Add(new HttpTransportBindingElement());

        //    HttpTransportBindingElement transport = new HttpTransportBindingElement();

        //    return new CustomBinding(abe, transport);
        //}

        //        private static System.ServiceModel.Channels.Binding GetAsymmetricBinding2(bool useHttps)
        //        {
        //            System.ServiceModel.Channels.AsymmetricSecurityBindingElement asbe = new AsymmetricSecurityBindingElement();
        //            asbe.MessageSecurityVersion = MessageSecurityVersion.WSSecurity11WSTrust13WSSecureConversation13WSSecurityPolicy12;

        //            asbe.InitiatorTokenParameters = new System.ServiceModel.Security.Tokens.X509SecurityTokenParameters { InclusionMode = SecurityTokenInclusionMode.Never };
        //            asbe.RecipientTokenParameters = new System.ServiceModel.Security.Tokens.X509SecurityTokenParameters { InclusionMode = SecurityTokenInclusionMode.Never };
        //            asbe.MessageProtectionOrder = System.ServiceModel.Security.MessageProtectionOrder.SignBeforeEncrypt;

        //            asbe.SecurityHeaderLayout = SecurityHeaderLayout.Strict;
        //            asbe.EnableUnsecuredResponse = true;
        //            asbe.IncludeTimestamp = false;
        //            asbe.SetKeyDerivation(false);
        //            asbe.DefaultAlgorithmSuite = System.ServiceModel.Security.SecurityAlgorithmSuite.TripleDesRsa15;
        ////asbe.EndpointSupportingTokenParameters.Signed.Add(new UserNameSecurityTokenParameters());
        //            asbe.EndpointSupportingTokenParameters.Signed.Add(new X509SecurityTokenParameters());

        //            CustomBinding myBinding = new CustomBinding();
        //            myBinding.Elements.Add(asbe);
        //            myBinding.Elements.Add(new TextMessageEncodingBindingElement(MessageVersion.Soap11, Encoding.UTF8));


        //            if (useHttps)
        //            {
        //                HttpsTransportBindingElement httpsBindingElement = new HttpsTransportBindingElement();
        //                httpsBindingElement.RequireClientCertificate = true;
        //                myBinding.Elements.Add(httpsBindingElement);
        //            }
        //            else
        //            {
        //                HttpTransportBindingElement httpBindingElement = new HttpTransportBindingElement();
        //                myBinding.Elements.Add(httpBindingElement);
        //            }


        //            return myBinding;
        //        }

        //        private static Binding GetAsymmetricBinding_MancaTimestampInResponse(bool useHttps)
        //        {
        //            AsymmetricSecurityBindingElement asbe = new AsymmetricSecurityBindingElement();
        //            asbe.MessageSecurityVersion = MessageSecurityVersion.WSSecurity11WSTrustFebruary2005WSSecureConversationFebruary2005WSSecurityPolicy11BasicSecurityProfile10;
        //                //WSSecurity11WSTrustFebruary2005WSSecureConversationFebruary2005WSSecurityPolicy11BasicSecurityProfile10;

        //            asbe.InitiatorTokenParameters = new X509SecurityTokenParameters { 
        //                InclusionMode = SecurityTokenInclusionMode.Never,
        //                X509ReferenceStyle = X509KeyIdentifierClauseType.Thumbprint
        //            };
        //            asbe.RecipientTokenParameters = new X509SecurityTokenParameters { 
        //                InclusionMode = SecurityTokenInclusionMode.Never,
        //                X509ReferenceStyle = X509KeyIdentifierClauseType.Thumbprint,
        //            };
        //            asbe.MessageProtectionOrder = MessageProtectionOrder.SignBeforeEncrypt;

        //            asbe.SecurityHeaderLayout = SecurityHeaderLayout.Strict;
        //            asbe.EnableUnsecuredResponse = true;
        //            asbe.IncludeTimestamp = true;
        //            asbe.SetKeyDerivation(false);
        //            asbe.DefaultAlgorithmSuite = SecurityAlgorithmSuite.TripleDesRsa15;
        //            //asbe.EndpointSupportingTokenParameters.Signed.Add(new UserNameSecurityTokenParameters());
        //            asbe.EndpointSupportingTokenParameters.Signed.Add(new X509SecurityTokenParameters());

        //            asbe.LocalClientSettings.DetectReplays = false;
        //            //asbe.LocalServiceSettings.DetectReplays = false;

        //            CustomBinding myBinding = new CustomBinding();
        //            myBinding.Elements.Add(asbe);
        //            myBinding.Elements.Add(new TextMessageEncodingBindingElement(MessageVersion.Soap12, Encoding.UTF8));


        //            if (useHttps)
        //            {
        //                HttpsTransportBindingElement httpsBindingElement = new HttpsTransportBindingElement();
        //                httpsBindingElement.RequireClientCertificate = true;
        //                myBinding.Elements.Add(httpsBindingElement);
        //            }
        //            else
        //            {
        //                HttpTransportBindingElement httpBindingElement = new HttpTransportBindingElement();
        //                myBinding.Elements.Add(httpBindingElement);
        //            }


        //            return myBinding;
        //        }

        //        private static Binding GetAsymmetricBinding(bool useHttps)
        //        {
        //            AsymmetricSecurityBindingElement abe =
        //                (AsymmetricSecurityBindingElement)SecurityBindingElement.
        //                CreateMutualCertificateBindingElement(
        //                MessageSecurityVersion.WSSecurity10WSTrust13WSSecureConversation13WSSecurityPolicy12BasicSecurityProfile10
        //                /*WSSecurity10WSTrustFebruary2005WSSecureConversationFebruary2005WSSecurityPolicy11BasicSecurityProfile10*/);

        //            X509SecurityTokenParameters istp =
        //               abe.InitiatorTokenParameters as X509SecurityTokenParameters;
        //            if (istp != null)
        //            {
        //                istp.InclusionMode = SecurityTokenInclusionMode.Never;
        //                istp.RequireDerivedKeys = true;
        //                istp.X509ReferenceStyle = X509KeyIdentifierClauseType.IssuerSerial;//.IssuerSerial; //Thumbprint
        //            }
        //            X509SecurityTokenParameters rstp =
        //            abe.RecipientTokenParameters as X509SecurityTokenParameters;
        //            if (rstp != null)
        //            {
        //                rstp.InclusionMode = SecurityTokenInclusionMode.Never;
        //                rstp.RequireDerivedKeys = true;
        //                istp.X509ReferenceStyle = X509KeyIdentifierClauseType.IssuerSerial;//.IssuerSerial; //Thumbprint
        //            }

        //            //abe.EndpointSupportingTokenParameters.SignedEncrypted.Add(new CreditCardTokenParameters());

        ////abe.AllowSerializedSigningTokenOnReply = true;

        //            abe.MessageProtectionOrder = MessageProtectionOrder.SignBeforeEncrypt;
        //            //abe.MessageProtectionOrder = MessageProtectionOrder.SignBeforeEncrypt; // SignBeforeEncryptAndEncryptSignature; // SignBeforeEncrypt; // EncryptBeforeSign
        //            abe.SecurityHeaderLayout = SecurityHeaderLayout.Strict;// SecurityHeaderLayout.LaxTimestampFirst; //SecurityHeaderLayout.Strict;
        //            abe.EnableUnsecuredResponse = true;
        //            abe.IncludeTimestamp = true;
        //            abe.LocalClientSettings.TimestampValidityDuration = new TimeSpan(1, 0, 0);
        //            abe.SetKeyDerivation(true);
        //            abe.DefaultAlgorithmSuite = SecurityAlgorithmSuite.TripleDesRsa15; // Basic128Rsa15;

        ////abe.EndpointSupportingTokenParameters.Signed.Add(new UserNameSecurityTokenParameters());

        //            abe.EndpointSupportingTokenParameters.Signed.Add(new X509SecurityTokenParameters());

        //            CustomBinding binding = new CustomBinding();

        //            binding.Elements.Clear();
        //            binding.Elements.Add(abe);
        //            binding.Elements.Add(new TextMessageEncodingBindingElement(MessageVersion.Soap11, Encoding.UTF8));

        //            BindingElement transport;
        //            if (useHttps)
        //            {
        //                binding.Elements.Add(new HttpsTransportBindingElement());
        //                transport = new HttpsTransportBindingElement();
        //            }
        //            else
        //            {
        //                binding.Elements.Add(new HttpTransportBindingElement());
        //                transport = new HttpTransportBindingElement();
        //            }

        //            return new CustomBinding(abe, transport);
        //        }
    }
}
