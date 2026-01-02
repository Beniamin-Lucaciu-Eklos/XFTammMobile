# MDM
### Meter Data Management

# Release Notes

<!------------------TEMPLATE-----------------
### X.X.X.0 (YYYY-MM-DD)
###### Dipendenze: EIP X.X.X.X, TAMM Y.Y.Y, VMDM J.J.J.J, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Added|Changed|Removed|Fixed] Description

-------------------------------------------->

### 3.5.12.3 (2025-06-23)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.21.0, VMDM 3.5.12.0, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Added] Aggiunta versione XSD di CustomerManagementOrderRequest 1.1 per gestire codice PEGI nelle riprogrammazioni display dell'Integration Kit Terranova (#77618)

### 3.5.12.2 (2025-06-20)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.21.0, VMDM 3.5.12.0, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Added] Inserito codice MDE nell'invio delle metriche (#76861)
- [Added] Aggiunta configurazione dell'azienda di default per l'invio delle metriche (#76862)
- [Added] Invio delle metriche al minuto anche se le metriche sono a zero (#76859)

### 3.5.12.1 (2025-05-29)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.21.0, VMDM 3.5.12.0, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Fixed] Aggiunta gestione delle versioni XSD per EnelTB: EnterMeter_Update_Request 1.4, EnterLVN_Remove_Lvs_Request 1.2, EnterLVN_Insert_Lvt_Request 1.2, EnterLVN_Remove_Lvt_Request 1.2, EnterLVN_Insert_SupplyPoint_Lvt_Request 1.2, EnterLVN_Remove_SupplyPoint_Lvt_Request 1.2
- [Fixed] Corretto tag principale in EnterLVNRequest 1.2 e EnterMeterRequest 1.4

### 3.5.12.0 (2025-05-20)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.21.0, VMDM 3.5.12.0, VDAT 2401, Reti 5.0.577.02, TAMM Mobile Z.Z.Z.Z
___

Nessuna modifica, versione di produzione.

### 3.5.11.1 (2025-05-19)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.21.0, VMDM J.J.J.J, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Changed] Riportato hotfix di versione 3.5.11.0 su versione 3.5.9.5

### 3.5.11.0 (2025-05-09)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.18.0, VMDM 3.5.8.0, VDAT 2335, Reti 5.0.572.01, TAMM Mobile Z.Z.Z.Z
___

VERSIONE HOTFIX CON MODIFICHE FATTE A PARTIRE DALLA VERSIONE 3.5.9.0

- [Fixed] Sulle code RabbitMQ, i messaggi inviati sono solo quelli relativi all'IDN del SAC sui cui è configurata la relativa coda

### 3.5.10.0 (2025-05-05)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.21.0, VMDM 3.5.10.0, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

Nessuna modifica, versione di produzione.

### 3.5.9.5 (2025-04-28)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.21.0, VMDM J.J.J.J, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Changed] Connessione alle code RabbitMQ tramite QueueDeclarePassive per adeguamento alle parametrizzazioni delle code IBM (nessuna creazione di code da parte di MDM nel caso non siano state configurate) (#76761)

### 3.5.9.4 (2025-04-14)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.21.0, VMDM J.J.J.J, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Added] Aggiunte risorse per LCC Process (task interno #76035 su TranslationTier)

### 3.5.9.3 (2025-04-09)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.21.0, VMDM J.J.J.J, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Added] Gestione processo Lettura dati da dispositivo - Curve di carico in modalità locale mediante Tamm Mobile (#76036)
- [Added] EnterLVNRequest1.2 (#73770)
- [Added] EnterMeterRequest1.4 - Remove meter (#73771)
- [Added] EnterMeterRequest1.4 (#73783)
- [Added] EnterMeterResponse1.4 (#73772)
- [Changed] EnterLVNRequest1.1 (#73768)
- [Added] EnterLVNResponse1.2 (#73766)
- [Added] EnterVvroRequest 1.2 (#73780)
- [Added] EnterVvroResponse 1.2 (#73781)
- [Added] PublishVVRO 1.1 (#73782)

### 3.5.9.2 (2025-03-25)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.20.0, VMDM J.J.J.J, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Fixed] Campagne automatiche: ridotto il numero di reiterazioni giornaliere (4 -> 2) e gestito caso di processi che andavano subito in KO (il generatore riprendeva il processo appena fallito) (#74631)
- [Fixed] Invio curve a CDM: Valorizzazione campo UCD con datetime.now in fase di popolamento della M_ILPDE (#74866)

### 3.5.9.1 (2025-03-18)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.19.0, VMDM J.J.J.J, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Added] Rotte di Health per Atlantica, Zecca e IBM (#73388)

### 3.5.9.0 (2025-03-17)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.19.0, VMDM 3.5.8.0, VDAT 2335, Reti 5.0.572.01, TAMM Mobile Z.Z.Z.Z
___

Nessuna modifica, versione di produzione.

### 3.5.8.2 (2025-03-05)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.19.0, VMDM 3.5.8.0, VDAT 2335, Reti 5.0.572.01, TAMM Mobile Z.Z.Z.Z
___

- [Added] Metriche per monitoraggio dei GME (#72185)
- [Added] Gestione 24° ora nel giorno del cambio dell'ora legale (marzo)  (#63866)
- [Changed] Modificato l'attributo MetricCode delle meta-metriche per farlo corrispondere al nome completo delle metriche (suffisso "total")

### 3.5.8.1 (2025-02-25)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.19.0, VMDM 3.5.8.0, VDAT 2335, Reti 5.0.572.01, TAMM Mobile Z.Z.Z.Z
___

- [Fixed] The Extended Status Word field of EnterMeter requests to ENEL is not specified if it is empty. 

### 3.5.8.0 (2025-02-10)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.18.0, VMDM 3.5.8.0, VDAT 2335, Reti 5.0.572.01, TAMM Mobile Z.Z.Z.Z
___

Nessuna modifica, versione di produzione.

### 3.5.7.13 (2025-01-30)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.18.0, VMDM J.J.J.J, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Fixed] Corretto l'inserimento di righe duplicate nella M_ILPQTH in seguito all'invio delle curve verso MDMM
- [Added] Aggiunta lingua polacca (#73412)
- [Added] Aggiunto parametro LogRolloverDays a TammMobileSettings (#73517)

### 3.5.7.12 (2025-01-17)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.17.0, VMDM J.J.J.J, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

Nessuna modifica, versione per delivery con nuovo frontend 1.17.0

### 3.5.7.11 (2025-01-17)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.16.0, VMDM J.J.J.J, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Changed] Ripristinate le tempistiche di invio delle meta-metriche e tolti gli aggiornamenti delle metriche ai fini di test (Task interno)

### 3.5.7.10 (2025-01-13)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.16.0, VMDM 3.5.7.0, VDAT 2290, Reti 568.01, TAMM Mobile Z.Z.Z.Z
___

Versione per analisi/test di OpenTelemetry:
- [Added] Aggiunto task al SV Core per ricreare periodicamente gli exporter di metriche e meta-metriche (Task interno)

### 3.5.7.9 (2025-01-10)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.16.0, VMDM 3.5.7.0, VDAT 2290, Reti 568.01, TAMM Mobile Z.Z.Z.Z
___

Versione per analisi/test di OpenTelemetry:
- [Changed] Modificato service name per meta-metriche (Task interno)

### 3.5.7.8 (2025-01-10)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.16.0, VMDM 3.5.7.0, VDAT 2290, Reti 568.01, TAMM Mobile Z.Z.Z.Z
___

Versione per analisi/test di OpenTelemetry:
- [Added] Aggiunto logger per la export delle metriche (Task interno)
- [Changed] Aggiornata libreria OTL (Task interno)
- [Changed] Ridotti tempi di export, solo per scopo di test (Task interno)
- [Changed] Incremento periodico di metriche sulle letture insieme alle meta-metriche, solo per scopo di test (Task interno)

### 3.5.7.7 (2025-01-09)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.16.0, VMDM 3.5.7.0, VDAT 2290, Reti 568.01, TAMM Mobile Z.Z.Z.Z
___

- [Changed] Curve mensili: Risolto ticket Timeout curve mensili Deval - Ticket 2024-08299 (71762)

### 3.5.7.6 (2024-12-20)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.16.0, VMDM 3.5.7.0, VDAT 2290, Reti 568.01, TAMM Mobile Z.Z.Z.Z
___

- [Changed] Modificato 'Esporta misure' affinché esporti sia le misure di fatturazione che quelle dell'attività (#67455)

### 3.5.7.5 (2024-12-18)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.16.0, VMDM 3.5.7.0, VDAT 2290, Reti 568.01, TAMM Mobile Z.Z.Z.Z
___

- [Changed] Per le metriche non relative a una specifica company, non si include l'attributo company_id (Task Interno)

### 3.5.7.4 (2024-12-03)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.15.0, VMDM 3.5.7.0, VDAT 2290, Reti 568.01, TAMM Mobile Z.Z.Z.Z
___

- [Fixed] Modificata opzione delle meta-metriche (TemporalityPreference) per non inviare ogni volta lo storico

### 3.5.7.3 (2024-12-03)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.15.0, VMDM 3.5.7.0, VDAT 2290, Reti 568.01, TAMM Mobile Z.Z.Z.Z
___

- [Added] Invio meta-metriche (#70720)
- [Added] Meccanismo di retry sul comando di Chain2 tramite modulo commerciale T-EMDM107 (#69229)

### 3.5.7.2 (2024-11-28)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.15.0, VMDM 3.5.7.0, VDAT 2290, Reti 568.01, TAMM Mobile Z.Z.Z.Z
___

- [Added] Enel TB - Enter meter request 1.3 (install/update): extendedStatusWord impostata concatendando i valori di EXTENDED_STATUS_WORD, EXTENDED_STATUS_WORD_2, EXTENDED_STATUS_WORD_3 forniti da app Enel
- [Added] Censimento modulo commerciale, e parametro di configurazione associato, T-EMDM107 - TAMM - MDM - Schedulatore automatico per processi non massivi
- [Added] Aggiunta correzione dei campioni sulle curve GME tramite TV = KVPI / KVSI (#69730)

### 3.5.7.1 (2024-11-21)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.15.0, VMDM 3.5.7.0, VDAT 2290, Reti 568.01, TAMM Mobile Z.Z.Z.Z
___

- [Fixed] Modificate le impostazioni di OpenTelemetry per far gestire correttamente a DAC il tipo di dati incrementale (histogram) e per non inviare ogni volta tutto lo storico

### 3.5.7.0 (2024-11-18)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.15.0, VMDM 3.5.7.0, VDAT 2290, Reti 568.01, TAMM Mobile Z.Z.Z.Z
___

Nessuna modifica, versione di produzione.

### 3.5.6.11 (2024-11-15)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.15.0, VMDM 3.5.6.0, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Added] Aggiunta configurabilità del trace per i device event (Task interno)

### 3.5.6.10 (2024-11-12)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.14.0, VMDM 3.5.6.0, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

Nessuna modifica, rebuild con nuova versione di CrossPlatform.Core

### 3.5.6.9 (2024-11-11)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.14.0, VMDM 3.5.6.0, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Fixed] aumentato limite massimo della lunghezza risposte nel connettore MDM2 nel caso di HTTPS

### 3.5.6.8 (2024-11-11)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.14.0, VMDM 3.5.6.0, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Fixed] gestione campi obbligatori durante l'invio a RETIAMM di letture ed eventi

### 3.5.6.7 (2024-11-08)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.14.0, VMDM 3.5.6.0, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Fixed] gestione richieste di tipo "Misure complete" in processi di tipo "Lettura dati"  (#71434)

### 3.5.6.6 (2024-11-08)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.14.0, VMDM 3.5.6.0, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Added] Moduli commerciali vari Tamm Mobile
- [Changed] Processi: abilitata la richiesta di tipo "Misure complete" in processi di tipo "Lettura dati"  (#71434)

### 3.5.6.5 (2024-11-07)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.14.0, VMDM 3.5.6.0, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Added] Proxy chiavi sicurezza meter verso RETIAMM (#67311)
- [Fixed] Gestione protocollo https dei client proxy

### 3.5.6.4 (2024-10-30)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.14.0, VMDM 3.5.6.0, VDAT TBD, Reti TBD, TAMM Mobile TBD
___

- [Changed] Invio comandi di Sostituzione/Sostituzione senza riprogrammazione/Installazione a Telegestori IBM/Zecca/Atlantica: la verifica del modulo commerciale (1G/2G) dipende dal tipo di meter atteso (vedi ExpectedMeterCode della richiesta WEB API) se valorizzato (#70877)
- [Added] Richieste di ordini di lavoro non pianificati di tipo Sostituzione in emergenza/Installazione in emergenza da Telegestori IBM/Zecca/Atlantica: la verifica del modulo commerciale (1G/2G) dipende dal tipo di meter posato (vedi InstalledMeterType dell'integration kit) (#70877)
- [Added] Richieste di ordini di lavoro non pianificati di tipo Rimozione in emergenza da Telegestori IBM/Zecca/Atlantica: la verifica del modulo commerciale (1G/2G) dipende dal tipo di meter determinato dalla matricola del misuratore rimosso (vedi codifica Enel del settimo carattere della matricola) (#70877)

### 3.5.6.3 (2024-10-18)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.14.0, VMDM 3.5.6.0, VDAT TBD, Reti TBD, TAMM Mobile TBD
___

- [Fixed] Corretto il calcolo di allarmi per autorisoluzione su rimozione device (Task interno)

### 3.5.6.2 (2024-10-16)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.14.0, VMDM 3.5.6.0, VDAT TBD, Reti TBD, TAMM Mobile TBD
___

- [Fixed] Corretto il calcolo di allarmi su comunicazioni mancanti e instabili per non considerare le comunicazioni attese nel futuro (Task interno)

### 3.5.6.1 (2024-10-14)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.14.0, VMDM 3.5.6.0, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z
___

- [Added] Parametrizzazione invio curve e letture verso CDM in base alla validità di totalizzatori e campioni quartorari (#66303)
- [Fixed] Corretto il calcolo di allarmi su comunicazioni mancanti e instabili quando non esistono statistiche sull'ultimo giorno (Task interno)
- [Added] Connettore MDM3-MDM2 GAS/Acqua: aggiornata interfaccia per aver a disposizione il metodo per ottenere cifrate le chiavi di sicurezza di un misuratore (#67311)

### 3.5.6.0 (2024-10-09)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.13.0, VMDM 3.5.6.0, VDAT 2268, Reti 5.0.565.04, TAMM Mobile TBD
___

Nessuna modifica, versione di produzione.

### 3.5.5.6 (2024-10-01)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.13.0, VMDM 3.5.5.0, VDAT TBD, Reti TBD, TAMM Mobile TBD
___

- [Fixed] Modificata la gestione rotte di health per SV EnelTB in modo da rilevare eventuali disconnessioni dalle code (#66188)

### 3.5.5.5 (2024-09-26)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.12.0, VMDM 3.5.5.0, VDAT TBD, Reti TBD, TAMM Mobile TBD
___

- [Fixed] Corretta la visualizzazione dei nomi dei servizi virtuali per il SAC IBM (#69001)
- [Added] Aggiunto alle metriche l'attributo type con valore "counter" per le metriche attuali (#70035)
- [Changed] Scartate le letture del 1970 (#69965)
- [Changed] In Letture e Curve i motorini di pulizia delle tabelle degli stati (M_IREAPH, M_ILPQPH) 
            eliminano le righe più vecchie in base al DTP (data processazione) e non più in base alla DTCL (data campione). 
            Se arriva una lettura/curva molto vecchia non viene eliminata subito dalla tabella degli stati

### 3.5.5.4 (2024-09-20)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.12.0, VMDM 3.5.5.0, VDAT TBD, Reti TBD, TAMM Mobile TBD
___

- [Added] Supporto ai SAC IBM (#69001)
- [Fixed] Negli XML dell'Integration Kit inviati ai SAC esterni per richieste di CMO, valorizzato anche il campo ExternalID (#69868)
- [Added] Connettore MDM3-MDM2 letture idriche raccolte in campagne walk by (#60673)

### 3.5.5.3 (2024-09-10)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.11.0, VMDM 3.5.5.0, VDAT TBD, Reti TBD, TAMM Mobile TBD
___

- [Changed] Modificato il controller di health secondo la modalità standard dei plugin EIP (#66188)

### 3.5.5.2 (2024-09-02)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.11.0, VMDM 3.5.5.0, VDAT TBD, Reti TBD, TAMM Mobile TBD
___

- [Added] Enel TB - Enter Meter Update: aggiunti parametri hwVersion,swVersion,applicative2SwVersion,fixedSwVersion  (#69200)
- [Added] Connettore MDM3-MDM2 GAS/Acqua raccolte con Dati a Isola: metodi di mapping per inviare gli eventi (#67759)
- [Changed] Aggregazione metriche al minuto (#68245)
- [Added] Aggiunte rotte di health per i servizi virtuali di telegestione, misure e connettori EnelTB, Reti Energia e MCDM (#66188)

### 3.5.5.0 (2024-08-29)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.11.0, VMDM 3.5.5.0, VDAT 2255, Reti TBD, TAMM Mobile TBD
___

Nessuna modifica, versione di produzione.

### 3.5.4.6 (2024-08-21)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.11.0, VMDM 3.5.1.0, VDAT TBD, Reti TBD, TAMM Mobile TBD
___

- [Fixed] Corretti i parametri di un controller per i custom report, attualmente non utilizzato dal frontend (task interno)

### 3.5.4.5 (2024-08-12)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.11.0, VMDM 3.5.1.0, VDAT TBD, Reti TBD, TAMM Mobile TBD
___

Nessuna modifica, rebuild del pacchetto per includere il frontend correttamente.

### 3.5.4.4 (2024-08-12)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.11.0, VMDM 3.5.1.0, VDAT TBD, Reti TBD, TAMM Mobile TBD
___

Versione di test per pubblicazione su Delivery: nessuna modifica al backend, nuova versione di Tamm 1.11.0

### 3.5.4.3 (2024-08-09)
###### Dipendenze: EIP 6.2.0.0, TAMM TBD, VMDM 3.5.1.0, VDAT TBD, Reti TBD, TAMM Mobile TBD
___

- [Fixed] Aggiunto nell'outcome l'ID dei reading item creati su richiesta del mobile


### 3.5.4.2 (2024-08-08)
###### Dipendenze: EIP 6.2.0.0, TAMM TBD, VMDM 3.5.1.0, VDAT TBD, Reti TBD, TAMM Mobile TBD
___

- [Fixed] Controllo sui dati di letture, curve ed eventi in arrivo da mobile


### 3.5.4.1 (2024-08-08)
###### Dipendenze: EIP 6.2.0.0, TAMM TBD, VMDM 3.5.1.0, VDAT TBD, Reti TBD, TAMM Mobile TBD
___

- [Changed] Processi e attività in campo: aggiunto parametro "Codice area geografica" in tutte le richieste di ordine di lavoro in campo comprensive di posa misuratore (installazione e sostituzione di ogni tipologia) (#68974)
- [Changed] Possibilità di disattivare le Trace nella pagina di configurazione EIP (#68315)
- [Added] Connettore MDM3-MDM2 GAS/Acqua raccolte con Dati a Isola (#67759)
- [Added] Gestione trace su connettore RETIAMM (task interno #68867)

### 3.5.4.0 (2024-07-22)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.10.0, VMDM 3.5.1.0, VDAT 2208, Reti 5.0.559.02, TAMM Mobile 4.1.29.0
___

- [Changed] Processi e attività in campo ENEL TB: applicata di default strategia CMO++/2G in fase di validazione/creazione XML/Odl Tamm Mobile, invece della 1G, in assenza di parametro ExecutionStrategyCode nella richiesta di creazione processo/attività in campo (#68058)
- [Added] Processo di Riprogrammazione con Tipo Comando Riprogrammazione dispositivo - ENEL TB: aggiunta strategia di esecuzione "Riprogrammazione 2G per meter 1G" per forzare l'invio del comando di riprogrammazione misure a seguito del comando primario (#67886)
- [Changed] Invio a MDMM delle curve per POD scambio 2G (#68233)

### 3.5.3.0 (2024-07-04)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.10.0, VMDM 3.5.1.0, VDAT 2208, Reti 5.0.559.02, TAMM Mobile 4.1.29.0
___

Versione per produzione, nessuna modifica rispetto alla versione 3.5.2.11

### 3.5.2.11 (2024-07-03)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.10.0, VMDM 3.5.1.0, VDAT 2208, Reti 5.0.559.02, TAMM Mobile 4.1.29.0
___

- [Fixed] Gestione code RabbitMQ con stesso nome su diversi Virtual Host (task interno)

### 3.5.2.10 (2024-06-17)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.10.0, VMDM 3.5.1.0, VDAT 2208, Reti 5.0.559.02, TAMM Mobile 4.1.29.0
___

- [Added] Aggiunto modulo tecnico per FIORENTINI SSM ICON 250 LTE

### 3.5.2.9 (2024-06-11)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.10.0, VMDM 3.5.1.0, VDAT 2208, Reti 5.0.559.02, TAMM Mobile 4.1.29.0
___

- [Added] Aggiunte risorse per visualizzazione pagina di configurazione interna (Virtual Host per RabbitMQ) (#66445)

### 3.5.2.8 (2024-06-11)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.9.0, VMDM 3.5.1.0, VDAT 2208, Reti 5.0.559.02, TAMM Mobile 4.1.29.0
___

Versione con log per bug fixing, nessuna modifica sostanziale


### 3.5.2.7 (2024-06-11)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.9.0, VMDM 3.5.1.0, VDAT 2208, Reti 5.0.559.02, TAMM Mobile 4.1.29.0
___

Versione con log per bug fixing, nessuna modifica sostanziale

### 3.5.2.6 (2024-06-11)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.9.0, VMDM 3.5.1.0, VDAT 2208, Reti 5.0.559.02, TAMM Mobile 4.1.29.0
___

Versione con log per bug fixing, nessuna modifica sostanziale

### 3.5.2.5 (2024-06-05)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.9.0, VMDM 3.5.1.0, VDAT 2208, Reti 5.0.559.02, TAMM Mobile 4.1.29.0
___
- [Added] Aggiunto un parametro opzionale nella configurazione interna dei sac Zecca per utilizzare i virtual host di RabbitMQ (#66445)

### 3.5.2.4 (2024-05-28)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.9.0, VMDM 3.5.1.0, VDAT 2208, Reti 5.0.559.02, TAMM Mobile 4.1.29.0
___

- [Fixed] Richiesta token per meter key secure per EnelTB: corretto il recupero di richiesta e risposta dal WS da visualizzare per il test delle chiavi (Portale Tamm > Configurazione interna) (Task interno)

### 3.5.2.3 (2024-05-28)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.9.0, VMDM 3.5.1.0, VDAT 2208, Reti 5.0.559.02, TAMM Mobile 4.1.29.0
___

- [Fixed] Richiesta meter key secure per EnelTB: corretto il recupero di richiesta e risposta dal WS da visualizzare per il test delle chiavi (Portale Tamm > Configurazione interna) (Task interno)
- [Fixed] Tradotte label in pagina dettaglio processo (#66315)

### 3.5.2.2 (2024-05-23)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.9.0, VMDM 3.5.1.0, VDAT 2208, Reti 5.0.559.02, TAMM Mobile 4.1.29.0
___

- [Fixed] Associazione dispositivo utente al meter: corretto il recupero della risposta dal WS

### 3.5.2.1 (2024-05-23)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.9.0, VMDM 3.5.1.0, VDAT 2208, Reti 5.0.559.02, TAMM Mobile 4.1.29.0
___

- [Fixed] Associazione dispositivo utente al meter: corretto il recupero della risposta dal WS

### 3.5.2.0 (2024-05-13)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.9.0, VMDM 3.5.1.0, VDAT 2208, Reti 5.0.559.02, TAMM Mobile 4.1.29.0
___

- [Added] Pagina Impostazioni portale EIP, tab Diagnostica - Trace: visualizzato messaggio di errore quando dalla configurazione non è possibile determinare le impostazioni salvate (#63079)
- [Fixed] Nei messaggi OperatorRequest per l'anagrafica operatori di Atlantica e Zecca, quando OperatorEmail è vuoto non includere il tag XML
- [Changed] Processi: configurazione programmazione misure in processi meter elettrici BT (#63141)
- [Added] Processi: aggiunto processo di configurazione dispositivo utente su sac ENEL TB (#52346)
- [Changed] Enel TB - Enter meter install/update: sostituito il valore ST hardcoded in parametro tecnologia con quello configurato in Impostazioni applicative (#64023)
- [Added] Aggiunti task nel servizio virtuale "Allarmi" per:
* generazione allarmi Mai Comunicante
* generazione allarmi di Stabilità Comunicazioni
* generazione allarmi Comunicazioni Assenti
* gestione trigger relativi ad allarmi su installazione e rimozione device
* autorisoluzione allarmi di comunicazione
* generazione allarmi KO Consecutivi
* generazione allarmi Disallineamento Clock
* generazione allarmi Totalizzatori Invalidi
* generazione allarmi Giorni Senza Consumo
* generazione allarmi Campioni Anomali
* generazione allarmi Campioni Invalidi
- [Added] Tamm Mobile: aggiunta chiave K1 in ordini di lavoro in campo su meter BT elettrici (#63985) 
- [Added] Salvataggio delle curve presenti negli ODL di lettura dati (#54880)
- [Changed] I messaggi custom per i display dei device vengono inviati al sac solo se specificati nei CMO o se configurati nei default (#63626)
- [Fixed] Troncamento dei messaggi di errore troppo lunghi durante l'aggiornamento dei comandi (task interno)
- [Fixed] Report comunicazioni mensili risultava sempre vuoto filtrando con data finale nel futuro, filtro "Effettive" impostato, modalità "Tutti i giorni" (#64063)

### 3.5.1.1 (2024-04-24)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.8.0, VMDM 3.4.6.0, VDAT 2208, Reti 5.0.559.02, TAMM Mobile 4.1.29.0
___
Versione per test campagne automatiche, 
- [Changed] Ottimizzazione query campagne automatiche

### 3.5.1.0 (2024-04-16)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.8.0, VMDM 3.4.6.0, VDAT 2208, Reti 5.0.559.02, TAMM Mobile 4.1.29.0
___

Versione per produzione, nessuna modifica rispetto alla versione 3.5.0.4

### 3.5.0.4 (2024-04-05)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.8.0, VMDM J.J.J.J, VDAT TBD, Reti TBD, TAMM Mobile 4.1.29.0
___

- [Fixed] Processi/Attività in campo: ricerca meter in solo magazzino misuratori senza verifica dati di posa e utenza, risoluzione di ricerca matricola su sostituzioni opportuniste legate a punto con POD di scambio (#63399)
- [Changed] Allineamento a Tamm Shared Libraries 2.2.2.0 con aggiornamento delle entità e helper SAC e Tamm Mobile
- [Fixed] Applicazione filtro su letture da inviare a MDMM provenienti da pratiche locali di tipo DataReading svolte dal telegestore (#63740)
- [Changed] Rename delle metriche , e delle configurazioni associate, relative a LP, DC e CMO
- [Changed] Campagne automatiche, aggiornamento query recupero PDM/Misuratore (#63978 kb DEV)
- [Fixed] Troncamento messaggi di errore troppo lunghi contenuti negli esiti dei CMO

### 3.5.0.3 (2024-03-25)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.7.0, VMDM J.J.J.J, VDAT TBD, Reti TBD, TAMM Mobile 4.1.29.0
___

- [Fixed] Query per il recupero della descrizione dell'errore dei trigger da visualizzare su portale TAMM
- [Fixed] Gestione risposte del SAC Terranova per creazione e aggiornamento anagrafica
- [Fixed] Rimosso mapping di HesTktGroup nelle publish relative a RRO perché non presente nel messaggio
- [Added] Costruttore CHINT (#63106)
- [Added] Costruttore LEVERTECH (#63106)
- [Added] Costruttore ISKRA_DLMS_HDLC (#63106)
- [Fixed] Gestite transazioni fallite tramite rollback
- [Fixed] Pagina Monitoraggio comunicazioni: mapping nome coda in caso di code con prefisso (es. IDN per Zecca) (#63079)
- [Changed] Enel TB, CMO 2G: sezione "Display" contiene i soli parametri attualmente valorizzati senza inserire i default (#57959)

### 3.5.0.1 (2024-03-05)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.6.1, VMDM J.J.J.J, VDAT TBD, Reti TBD, TAMM Mobile 4.1.29.0
___

- [Fixed] Query di recupero curve da inviare a MDMM per i pod di scambio 1G (#61844)
- [Added] Aggiunto metodo per il recupero delle statistiche sulle campagne automatiche (#57509)

### 3.5.0.0 (2024-02-28)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.6.1, VMDM J.J.J.J, VDAT TBD, Reti TBD, TAMM Mobile 4.1.29.0
___

- [Fixed] Pagina Monitoraggio comunicazioni: mapping messaggi tracciati e codici del "tipo contenuto" (#61070)
- [Added] Aggiunti template EN/IT per importazione massiva pagina attività in campo (internal #60459)
- [Changed] Rimozione obbligo aggiornamento riferimenti incrociati con SAC Terranova in caso di introduzione nuovi protocolli (enum Costruttore) nei metodi di creazione anagrafica (CreaPDR2), aggiornamento anagrafica (AggiornaDatiPDR2), configurazione protocolli SAC (SetDriverNamebyDisco2) (#sac #61894)
- [Added] Aggiunte metriche configurabili su Daily Closure (#59803) e CMO (#60088)
- [Fixed] Creazione trigger sulle pose: modificando la posa di un meter Enel con relativi trigger Enel disabilitati e Trn abilitati, si generava un trigger Trn.
- [Added] Invio esito pratiche locali di lettura dati nel sistema Telegestore (Atlantica/Zecca) a MDMM (#61696)
- [Added] Invio esito RRO Automatiche a MDMM (#61071)

### 3.4.6.0 (2024-02-13)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.6.1, VMDM J.J.J.J, VDAT VDAT2172, Reti TBD, TAMM Mobile 4.1.29.0
___

Modifiche solo nel frontend

### 3.4.5.0 (2024-02-07)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.5.5, VMDM J.J.J.J, VDAT TBD, Reti TBD, TAMM Mobile 4.1.29.0
___

- [Changed] Invio dati di performance CMO: modifica validazione moduli #61269 

### 3.4.4.1 (2023-02-06) 
###### Dipendenze: EIP 4.1.8.1, TAMM 1.4.0, VMDM 3.3.10.0, VDAT TBD, Reti TBD, TAMM Mobile 4.1.29.0

Hotfix a partire dalla versione eip.mdm 3.3.10.0 e 3.3.9.0 degli altri repository perchè la versione 3.3.10.0 del crossPlatform.core non compilava a causa 
dell'interfaccia ITrnInitializable

-[Changed] modificata query di recupero curve da inviare a MDMM, sostituite join con NTOBJ con la tabella UTPAR2G

### 3.4.4.0 (2024-01-26)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.5.5, VMDM J.J.J.J, VDAT TBD, Reti TBD, TAMM Mobile 4.1.29.0
___

- [Added] Attività in campo mobile - Lettura dati: aggiunto mapping TAMM -> Odl Tamm Mobile per acquisizione delle letture istantanee in campo (#57256 #workforceorder #tammmobile)
- [Added] Pagina test di comunicazione: aggiunta colonna Sincronizza clock (internal #60341)
- [Changed] Pagina Monitoraggio comunicazioni: gestione messaggio raw in modalità preview per ricerca in griglia, rimosse colonne CID e CIDL (Id e Id collegato), rimossi Sistemi non ancora gestiti (MDMM, MDMW, MCDM, IBM, RETI) e tecnologia Web Api non ancora gestita (internal #60286, internal #60114, internal #60296)

### 3.4.3.0 (2024-01-16)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.5.4, VMDM 3.4.0.0, VDAT TBD, Reti TBD, TAMM Mobile 4.1.29.0
___

- [Added] Annullamento processi - Log: aggiunta risorsa per diagnostica M_PROCLOG (#25028)


### 3.4.2.1 (2024-01-16)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.5.3, VMDM 3.4.0.0, VDAT TBD, Reti TBD, TAMM Mobile 4.1.29.0
___

- [Added] Comunicazioni dispositivo - SAC (Registro/Test di comunicazione): aggiunto elemento specifico di errore modem in campo "Motivo del fallimento" (vedi ModemError) (#59810)
- [Added] Web API di ricerca Comandi dei Processi: aggiunti i comandi di annullamento (vedi tab esecuzione del dettaglio di un processo) (#25028)
- [Fixed] Vettoriamento attivo in report Comunicazioni mensili (#56063)
- [Changed] Pagina Monitoraggio comunicazioni: formattazione righe in report (tutto in unica riga) (internal #60031)

### 3.4.1.0 (2023-12-22)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.5.0, VMDM 3.4.0.0, VDAT TBD, Reti TBD, TAMM Mobile 4.1.29.0
___

Ricompilazione per utilizzo CrossPlatform.Core versione 2.2.1.0 (Impostazione schema di sessione Oracle)

### 3.4.0.0 (2023-12-21)
###### Dipendenze: EIP 6.2.0.0, TAMM 1.5.0, VMDM 3.4.0.0, VDAT TBD, Reti TBD, TAMM Mobile 4.1.29.0
___

- [Added] Monitoraggio comunicazioni (#55930):
* pagina Impostazioni portale EIP: aggiunta sezione "Monitoraggio configurazioni"
* servizio virtuale MDM - Core: aggiunto task "Processing trace comunicazioni bufferizzate"
* servizio virtuale MDM - Core: aggiunto task "Pulizia trace comunicazioni su DB"
* scrittura in tabella M_MDMCOMTRACE per tecnologie Web Service (SAC Terranova, WS Chiavi Enel) e Code (Enel TB, Atlantica)
* Web Api per pagina "Monitoraggio comunicazioni"
- [Removed] Tabella M_JMSLOG (#55930)
- [Added] OpenTelemetry: aggiunto supporto per acquisizione e invio metriche di tipo LP (xml acquisiti, elementi inseriti su db, elementi inviati a CDM) (#56887 #metrics)
- [Fixed] Enel TB/Atlantica: ripristinato salvataggio file su filesystem a seguito di un errore in fase di processing di un messaggio scodato (#eneltb #atlantica)
- [Changed] Gestione trigger: ribaltamento su tabella storico (M_TRIGH) dei campi Stato (FST) e Dettaglio errore (FSTD) e rimosso flag di skip (FSKIP) che diventa uno stato (FST='X') (#59037 #trigger)
- [Changed] Integration kit telegestori 2G: in SupplyPointRequest il campo LineExternalId diventa opzionale e a testo libero, in LowVoltageNetworkInventoryRequest i campi SubstationCode/SubstationExternalId/TransformerCode/TransformerExternalId/LineExternalId/LineCode diventano a testo libero
- [Added] Aggiunta gestione nuovo SAC di tipo Zecca: configurazione da portale, utilizzo code RabbitMQ e creazione comandi da trigger (#57820)
- [Changed] Pagina Comandi: sblocco comandi multi-servizio (es. Anagrafiche Operatori, Unità operative, etc.) (#59254)
- [Added] Processi: annullamento CMO locali e remoti con SAC ENEL TB e Atlantica (#25028)
- [Changed] Comandi: Gruppo POD e Id linea opzionali in Creazione/Aggiornamento anagrafico PdM (#59162)
- [Changed] Servizio virtuale "Connettore Reti Energia", task "Invio notifiche dati di commissioning meter 1G/2G": ottimizzazione query (#59560)
- [Added] Comunicazioni dispositivo - SAC (Registro/Test di comunicazione): aggiunti elementi specifici di errore modem in campo "Motivo del fallimento" (vedi ModemNoCarrier, ModemNoAnswer, ModemBusy) (#58278)
- [Added] Web Api per interfaccia Web per ricerca storico trigger (#57277)
- [Fixed] Fix vari per compatibilità Oracle (#55599)
- [Added] Processo "Lettura dati dispositivo" con comando di lettura totalizzatori istantanei e ultimo periodo di fatturazione (#57256)
- [Added] Vettoriamento attivo in web api Comunicazioni mensili (#56063)
- [Changed] EIP.Model 6.2.0

### 3.3.10.0 (2023-11-28)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.4.0, VMDM 3.3.10.0, VDAT TBD, Reti TBD, TAMM Mobile Z.Z.Z.Z

- [Added] Servizi Virtuali Enel TB: aggiunti consumer code Enel TwoBeat per RRO, LP e DC (#57264)
- [Added] Servizio virtuale Telegestione: aggiunto task di creazione automatica di campagne remote di lettura dati (RRO automatiche)  (#50141)
- [Added] Webapi per la configurazione dell'automatismo di creazione campagne remote di lettura dati (RRO automatiche)  (#50141)
- [Added] Campagne Lettura dati: gestione processi duplicati, sullo stesso PdM, relativi a campagne di lettura dati in modalità di esecuzione remota (#workorder #56436)
- [Added] Enel TB - Enter meter install 1.3: gestito parametro applicative2SwVersion (vedi parametro APP2_SOFTWARE_VERSION di app MeterProgrammer)  (#56248)
- [Added] Configurazione sequenzialità/parallelizzazione dei task di processazione di letture, curve, dati dispositivo e comunicazioni da portale EIP (#57643)
- [Added] Aggiornamento per compatibilità Oracle
- [Added] Implementata funzionalità di report in tutti i controller che implementano ReportV1UnitOfWork (#56009), nuovi report implementati: Anagrafiche/Anagrafica PdM/Generale, Anagrafiche/Altre anagrafiche/Firmware, Telegestione/Campagne, Telegestione/Comandi, Configurazione/Moduli, Configurazione/Utenti/Profili, Diagnostica/Comunicazioni/Registro, Diagnostica/Comunicazioni/Test di comunicazione, Diagnostica/Comunicazioni/Parametri, Diagnostica/Comunicazioni/Eventi, Portale gestione mobile/Attività in campo (#56009)
- [Fixed] Enel TB - Mapping campi vtOk e vtKo (numero variazioni sotto la soglia e sopra la soglia) in Publish VVRO (#eneltb #57814)
- [Changed] Enel TB - Aggiornato mapping PublishViro1.1 (Phase) (#eneltb #58008)
- [Added] Processi/Attività in campo: aggiunti parametri KAPI/KASI in ordine di lavoro Tamm Mobile con comando Reset diagnostica (#57863)
- [Added] Attività in campo: aggiunti controlli KAPI/KASI nella funzione di importazione massiva per comando di Reset Diagnostica (#57938)
- [Added] Protocolli SAC Terranova EMH_DLMS e EMH_MODE_E_DLMS (#sac #58564)

### 3.3.8.1 (2023-11-07)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.3.0, VMDM 3.3.4.0, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___

- [Fixed] Metodo per marcatura comandi da inviare a blocchi verso Atlantica ed Enel Two Beat (RRO): fixata marcatura dei soli comandi appartenenti alla stessa campagna
- [Fixed] Metodo per processing letture (M_IREAP) e curve (M_ILPQP): aggiunta pulizia elementi bloccati nelle tabelle di export (M_IREAT, M_ILPQT)

### 3.3.7.0 (2023-10-04)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.3.0, VMDM 3.3.4.0, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___

- [Fixed] Servizio virtuale Letture e curve: Fix invio curve a MDMM (APQ, IPQ, ASQ, ISQ)

### 3.3.6.0 (2023-10-03)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.3.0, VMDM 3.3.4.0, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___

- [Fixed] Servizio virtuale Letture e curve: Fix invio curve a MDMM (APQ, IPQ, ASQ, ISQ)


### 3.3.5.0 (2023-09-28)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.3.0, VMDM 3.3.4.0, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___

- [Fixed] Servizio virtuale Letture e curve: Fix gestione righe duplicate


### 3.3.4.0 (2023-09-26)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.2.0, VMDM 3.3.4.0, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___

- [Removed] Campagne Lettura dati: gestione processi duplicati, sullo stesso PdM, relativi a campagne di lettura dati in modalità di esecuzione remota (#workorder #56436)


### 3.3.3.3 (2023-09-25)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.2.0, VMDM 3.3.2.0, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___
- [Fixed] Aggiornamento protocolli abilitati su SAC Terranova: gestione risposta da SAC per completamento trigger.

### 3.3.3.2 (2023-09-22)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.2.0, VMDM 3.3.2.0, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___
- [Added] Campagne Lettura dati: gestione processi duplicati, sullo stesso PdM, relativi a campagne di lettura dati in modalità di esecuzione remota (#workorder #56436)

### 3.3.3.1 (2023-09-20)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.2.0, VMDM 3.3.2.0, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___
- [Fixed] Gestito inserimento curve verso CDM per meter con pod di scambio. Se si attivava l'inversione dei canali la procedura duplicava le righe.
- [Fixed] Fix avvio del task per il calcolo degli allarmi delle comunicazioni mensili.


### 3.3.3.0 (2023-09-19)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.2.0, VMDM 3.3.2.0, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___
- [Fixed] Gestito inserimento letture verso CDM per meter con pod di scambio. Se si attivava l'inversione dei canali la procedura duplicava le righe.

### 3.3.2.0 (2023-09-08)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.2.0, VMDM 3.3.2.0, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___
- [Changed] Enel Two BEAT: gestione risposta da Web Service QueryMeterKey di lunghezza superiore a 4096 bytes per misuratori con matricola che inizia con "23E" (#56246 #eneltb)
- [Added] Campagne walk-by: task di processazione campagne walk-by in servizio virtuale Tamm Mobile (#51346)
- [Added] Campagne walk-by: Web API interfaccia Web per crezione, aggiornamento e ricerca campagne (#51346)
- [Added] Campagne walkby: Web API interfaccia Wfm per download e upload campagne da Tamm Mobile (#51346)
- [Added] Processi: gestione processo di tipo Lettura Dati con esecuzione locale tramite telegestore (es. Atlantica) (#56112)
- [Added] Campagne: gestione campagne di tipo Lettura Dati con esecuzione locale tramite telegestore (es. Atlantica) (#56112)
- [Fixed] Processi - ENEL Two BEAT: valorizzazione campi Display Codice Cliente (EID_CUSTOMER), Venditore (TRADER_NAME) e Telefono Venditore (TRADER_PHONE) con default '-' in caso di ricezione stringa vuota da Erp (ad oggi solo RETI) (#56637 #eneltb)
- [Changed] Esportazione letture a CDM: gestione canali invertiti (#56575 #virtualservice #reading)
- [Changed] Esportazione curve a CDM: gestione canali invertiti (#56575 #virtualservice #loadprofile)
- [Changed] Trigger anagrafici PdM: valorizzazione PositionMunicipality mendiante descrizione comune (CSE.DCOM) (#56687 #trigger)
- [Fixed] Caricamento parziale della sezione di configurazione del virtuale Telegestione: corretto nome risorsa e gestita casisitica per scenari futuri

### 3.3.1.0 (2023-09-07)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.2.0, VMDM 3.3.1.0, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___
Versione sostituita dalla 3.3.2.0 per errore nella gestione dei canali invertiti

### 3.3.0.0 (2023-07-21)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.2.0, VMDM 3.3.0.0, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___
- [Added] Servizio virtuale "MDM - Connettore Reti Energia", task "Invio informazioni di messa in servizio 2G": Aggiunto recupero ed invio verso MDMW dei totalizzatori di energia immessa e valori in fascia 4, 5, 6 (#49909 #virtualservice #reti)
- [Added] Servizio virtuale "MDM - Connettore Reti Energia", task "Invio notifiche sullo stato di installazione e raggiungibilità": aggiunto Export a plugin MDMW di dati raggiungibilità, linea e fase (#virtualservice #reti)
- [Added] Portale EIP -Impostazioni EIP.MDM: parametrizzazione delle credenziali EIP.AUTH (#52372)
- [Changed] Totalizzatori: riviste tipologie di totalizzatori per servizio Acqua e Gas (#50868)
- [Added] Impostazioni applicative - Configurazione SAC: aggiunta tipologia SAC Atlantica(#53867)
- [Added] Atlantica: Allineamento anagrafico unità operative e generazione trigger (#53152)
- [Added] Atlantica: Allineamento anagrafico Operatori di campo e generazione trigger (#53153)
- [Added] Atlantica: processazione trigger anagrafici e creazione comandi stand-alone 
- [Changed] Impostazioni applicative - Impostazioni per allineamento anagrafico e trigger: Modificata la configurazione per abilitare la creazione dei diversi tipi di trigger sui vari servizi
- [Changed] Aggiornamento procedura di creazione dei trigger da M_MSEEX  (#54633)
- [Added] API WEB: aggiunta rotta per recupero operatori e unità operative (#54806)
- [Changed] Aggiornamento allineamento anagrafico Misuratori e Pose e generazione trigger (#54633)
- [Added] Impostazioni applicative - Impostazioni per allineamento anagrafico e trigger: configurazione generazione trigger per l'invio dei protocolli abilitati al SAC Terranova
- [Added] Processi: aggiunta gestione di processi non pianificati da HES (Sostituzione/Installazione/Rimozione in emergenza) (#55315)
- [Changed] Processi: rimossi default hardcoded (applicati solo i default da Impostazioni applicative) (#55690)
- [Added] Processi: gestione campi di diagnostica M_PROC.DATCRS/DTCRS/DATCRR/DTCRRR per salvataggio richiesta inviata e risposta ricevuta a seguito di comunicazione esito a plugin EIP.MDMM e EIP.MDMW (#55743)
- [Added] Gestione modulo commerciale T-ECON063 TAMM - CONN - Interfaccia dati LVN vs sistema di telegestione Atlantica (#55316)
- [Added] Gestione modulo commerciale T-ECON064 TAMM - CONN - Interfaccia anagrafiche base vs sistema di telegestione Atlantica (#55316)
- [Changed] Curve: gestione validità campione della 23esima ora nel giorno del cambio da ora solare a ora legale (#54553 #loadprofile)
- [Added] Web API Comunicazioni: ricerca comunicazioni scartate (#54532 #devicecommunication)
- [Added] Web API Curve: ricerca curve scartate (#51952 #loadprofile)
- [Added] Web API Curve: gestione campioni interruzione (#48704 #loadProfile)
- [Changed] Reingegnerizzazione workflow letture (#47865 #reading #virtualservice)
- [Changed] Reingegnerizzazione workflow eventi (#47864 #deviceevent #virtualservice)
- [Changed] Reingegnerizzazione workflow dati dispositivi (#devicedata #virtualservice)
- [Changed] Reingegnerizzazione workflow comunicazioni dispositivo (#devicecommunication)
- [Changed] Reingegnerizzazione workflow curve (#loadprofile #virtualservice)
- [Added] Aggiunto servizio virtuale "Allarmi", con task:
* "Generazione allarmi da evento"
* "Pulizia allarmi da evento elaborati"
- [Added] Impostazioni applicative - Impostazioni mobile: gestione configurazione "ID Meter programmer" (#56005)
- [Fixed] Comunicazioni mensili - RIcerca/Esportazione report: gestione righe (KSE) duplicate (#55377)

### 3.2.10.1 (2023-06-29)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.1.31, VDAT 2061, Reti 5.0.546.03, TAMM Mobile 4.0.23.0

- [Changed] Servizio virtuale "MDM - Connettore MCDM", task "Esportazione curve". Gestione rapporto Kapi / Kapi < 1 (es. 0.2) (#55393 #loadprofile)

### 3.2.10.0 (2023-06-26)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.1.31, VDAT 2061, Reti 5.0.546.03, TAMM Mobile 4.0.23.0

- [Added] Servizio virtuale "MDM - Connettore Reti Energia", task "Invio informazioni di messa in servizio 2G". Aggiunto recupero ed invio verso MDMW dei totalizzatori di energia immessa e valori in fascia 4, 5, 6 (#49909 #virtualservice #reti)

### 3.2.9.2 (2023-06-23)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.1.31, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___

- [Added] Gestione modulo commerciale T-ECON062 TAMM - CONN - Gestione ordini in campo con sistema di telegestione Atlantica (CMO locali)
- [Added] Gestione modulo commerciale T-ECON060 TAMM - CONN - Interfaccia standard vs sistema di telegestione Atlantica per meter 1G per CMO locali/telegestione, ordini massivi di lettura, commissioning, letture e curve spontanee
- [Added] Gestione modulo commerciale T-ECON061 TAMM - CONN - Interfaccia standard vs sistema di telegestione Atlantica per meter 1G per CMO locali/telegestione, ordini massivi di lettura, commissioning, letture e curve spontanee

### 3.2.9.1 (2023-06-14)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.1.31, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___

- [Fixed] Ripristinato Terranova ORM 1.61.11 quindi funzionalità di ribaltamento letture da tabella di frontiera

### 3.2.9.0 (2023-06-06)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.1.31, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___

- [Changed] Query ribaltamento M_ILPQ => M_ILPDE: normalizzazione campioni in caso di GME (#54756 #loadprofile)

### 3.2.8.0 (YYYY-MM-DD)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.1.31, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___

- [Changed] Rinominato ruolo interconnessione immesso e Misura Immesso


### 3.2.7.0 (2023-05-22)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.1.30, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___

- [Changed] Anagrafica meter: sincronizzazione indirizzo fisico su SAC TRN (#50382)
- [Changed] Anagrafica meter: sincronizzazione daylight saving time (DST) su SAC TRN (#50389)
- [Added] Pagina impostazioni applicative - Impostazioni generali MDM: gestione anagrafiche configurabili per servizio (#50381)
- [Changed] Allineamento (M_MMUEX,M_MSEEX) e creazione-modifica (MSE) anagrafiche con parametrizzazione per servizio(#50381)
- [Added] Dashboard: web api per sezione allarmi  (#49502)
- [Changed] Trigger anagrafiche: gestione con parametrizzazione (skip/processazione/cancellazione) (#50074)
- [Added] Pagina impostazioni applicative - Impostazioni SAC di tipo terranova: configurazione per gestione trigger anagrafiche (skip/processazione/cancellazione) (#50074)
- [Added] Ricerca chiavi dispositivo su SAC: esposto filtro Id Telelettura in Web Api Tamm Mobile (#50543 #tammmobile)
- [Changed] Invio comandi a blocchi a HES Terranova: i comandi non supportati vengono esitati KO senza influire sull'invio dei restanti comandi del blocco (#50666 #sac)
- [Changed] Query di ricerca per pagina Comunicazioni mensili: fixato numero di elementi estratto che causava "buchi" in visualizzazione, fixata duplicazione righe, aggiunto filtro per Tipo Pdm, ridotti tempi di esecuzione (#50337 #devicecommunication)
- [Added] Dashboard: web api per sezione comunicazioni mensili  (#50601)
- [Changed] Trigger di anagrafica meter: gestione use case di modifica data di rimozione, da rimosso a reinstallato (#50679)
- [Added] Pagine Curve mensili e Curve: colonna stato (campo MSE.FMS) (#50597, #50596)
- [Added] Trigger di anagrafica meter: gestione use case di modifica data di attivazione di un dispositivo già posato (#50964)
- [Changed] Curve: Aggiornata lista elementi visualizzati nel Filtro Tipo Pdm (#50731)
- [Changed] Allarmi: Aggiornata lista elementi visualizzati nel Filtro Tipo Pdm (#50834)
- [Changed] Comunicazioni mensili: Aggiornata lista elementi visualizzati nel Filtro Tipo Pdm (#50834)
- [Changed] Eventi: Applicato filtro per servizio alla lista dei messaggi normalizzati della risorsa TammResourceSetKind.MdmDeviceEvent (#50835)
- [Added] Totalizzatori: Aggiunto filtro classe dimensionale (#50836)
- [Added] Curve mensili: Aggiunto filtro classe dimensionale (#50836)
- [Added] Curve giornaliere: Aggiunto filtro classe dimensionale (#50836)
- [Added] Curve giornaliere: Aggiunto filtro stato (#50598)
- [Added] Curve mensili: Aggiunto filtro stato (#50598)
- [Added] Trigger di anagrafica meter: gestione use case di modifica matricola misuratore di un dispositivo già posato (#51370)
- [Added] Trigger di anagrafica meter: allineamento anagrafico su sac solo per ruoli "Produzione", "Produzione fotovoltaico", "Prelievo", "Immissione", "Interconnessione prelievo", "Misura" (#51444)
- [Changed] Comando "Forza chiamata": esito comando dipende dall'esito dell'effettiva comunicazione tra sac e dispositivo (#51679 #sac #command)
- [Changed] Gestione certificati per WS sicuri Enel2Beat: configurabilità del Certificate DNS Identity per client e service (Configurazione Interna - Impostazioni Applicative) per controllo identità server (#50333)
- [Added] Enel Two BEAT: Enter VVRO Request e Response, versione 1.1 (#51991)
- [Changed] Rotte generazione report di ricerca: I settings sono passati nel body della richiesta e non in querystring (la generazione report delle curve giornaliere andava in errore per il querystring troppo lungo) (#52099)
- [Changed] Query ribaltamento M_ILPQ => M_ILPDE: gestione GME (#52328 #loadprofile) 
- [Added] Totalizzatori: Aggiunto filtro stato device
- [Changed] Gestione "safe" Tipo PDM: il ruolo recuperato da reti viene gestione come stringa e rimappato su l'enumerato MdmPhysicalDeliveryPointsCategory per evitare errori di mapping. Se la chiave non è conosciuta viene restituito null.
- [Fixed] Fix segnalazione (Test 45, #50389): dopo la modifica del DST (Daylight Saving Time), i successivi messaggi a SAC di aggiornamento e creazione PDR includono il nuovo valore.
- [Changed] Rimosso hint force order dalla query di invio curve 1g a MDMM
- [Changed] Trigger anagrafici GME: generati per Colonne di Ricarica (R), non generati per Interconnessione Immesso (I) (#53782)



### 3.2.6.0 (2023-04-24)
###### Dipendenze:  EIP 4.1.8.1, TAMM 1.1.29, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___

- [Fixed] ottimizzazione query per notifica RRO verso RETIEnergia

### 3.2.5.0 (2023-03-29)
###### Dipendenze:  EIP 4.1.8.1, TAMM 1.1.29, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___

- [Fixed]  Elaborazione Comunicazioni dispositivo: gestione comunicazioni meter nello stesso minuto (#trasmissioni #52527)

### 3.2.4.0 (2023-01-27)
###### Dipendenze:  EIP 4.1.8.1, TAMM 1.1.29, VDAT 1979, Reti 5.0.538.05, TAMM Mobile 4.0.23.0
___

- [Added] Anagrafica meter: gestione access server (vedi MMU.FCM = 4) (#47427)
- [Added] Gestione access server in allineamento anagrafica meter su SAC Terranova (#47427 #sac)

### 3.2.3.0 (2023-01-23)
###### Dipendenze:  EIP 4.1.8.1, TAMM 1.1.28, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___

- [Added] Web Api interfaccia Tamm Mobile: invio curve quartorarie (#49888 #tammmobile #loadprofile)
- [Added] Web Api interfaccia Tamm Mobile: invio totalizzatori (#49888 #tammmobile #reading)
- [Added] Web Api interfaccia Tamm Mobile: invio eventi (#49888 #tammmobile #deviceevent)
- [Changed] Enel Two BEAT, VVRO: rename code request, response, publish (#50190 #eneltb)

### 3.2.2.0 (2023-01-18)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.1.28, VDAT 1975, Reti TBD, TAMM Mobile 4.0.23.0
___

- Versione creata per ri-caricamento frontend su delivery EIP

### 3.2.1.0 (2023-01-16)
###### Dipendenze: EIP 4.1.8.1, TAMM 1.1.28, VDAT TBD, Reti TBD, TAMM Mobile 4.0.23.0
___

- [Added] Web Api aggiornamento plugin: aggiunte validazioni di coerenza. Se SAC Terranova verifica assenza parametri specifici per BEAT (connection factory, funzionalità Url principale, etc.) e viceversa (protocolli abilitati) (#45808 #sac)
- [Added] Impostazioni applicative SAC: nuova opzione di sicurezza "Enel2Beat Secure with Token" e gestione Url + Id utente per recupero token (#45808 #eneltb)
- [Added] Enel Two BEAT: gestione Web Service QueryMeterKey versione 1.1 e nuovo Web Service GetSecurityToken versione 1.0 per recupero chiavi dei meter con meccanismo di sicurezza aggiuntivo basato su token in header richiesta (#45808 #eneltb)
- [Changed] Generazione report in formato PDF: introdotta libreria Telerik (rimossa iTextSharp) (#47978 #report)
- [Added] Enel Two BEAT: gestione nuove versioni Xsd per Enter Meter (1.3), Publish CMO (1.1), Publish Load Profile (1.1), Publish VIRO (1.1) (#45803 #45804 #45805 #45806 #45807 #eneltb)
- [Added] Connettore SAC Terranova: Aggiunto al trigger di aggiornamento anagrafica su SAC il flag per disabilitare la sincronizzazione clock (M_MSEX.NCLK) (#46751 #sac)
- [Added] Connettore SAC Terranova: Aggiunta ai metodi di creazione ed aggiornamento anagrafica su SAC l'informazione sulla Time Zone (SINFO.TMZ) (#46751 #sac)
- [Added] Servizio virtuale "MDM - Tamm Mobile". Task gestiti:
* Gestione licenze, spostamento del metodo schedulato "Tamm Mobile - Manager licenze"
* Processo di elaborazione ordini di lavoro, spostamento del metodo schedulato "DSO - Avanzamento Attività in campo"
(#46963  #tammmobile #workforceorder #scheduler #virtualservice)
- [Changed] Classe dimensionale per servizio Elettrico: GME, Monofase, Trifase, Trifase semidiretto (#47232) 
- [Added] Anagrafiche meter per servizio Elettrico: gestione parametri operativi Ip, Porta, Modalità di comunicazione, Flag Escluso da sincronizzazione clock (#45985)
- [Added] Test di comunicazione: aggiunto Ticket (Guid) alla richiesta, verrà ritornato dal SAC Terranova al termine della comunicazione (#46973 #sac)
- [Added] Servizio virtuale "MDM - Connettore SAC Terranova": aggiunti task 
* "Allineamento firmware" (#46739 #virtualservice #sac)
* "Invio comandi" (#45179 #virtualservice #sac)
- [Added] Servizio virtuale "MDM - Connettore Reti Energia". Task gestiti:
* Invio esito comandi stand alone, spostamento del metodo schedulato "Comandi stand-alone – Invio esiti a Erp"
* Invio esito ordini di lavoro, spostamento del metodo schedulato "Odl Invio esiti a Erp"
* Processazione e invio dati commissioning, spostamento del metodo schedulato "Notifiche dati di commissioning meter 1G/2G"
* Processazione e invio dati messa in servizio 2G, spostamento del metodo schedulato "2G –Invio informazioni Messa in Servizio"
* Invio curve di carico, spostamento del metodo schedulato "LP - Esportazione Curve di carico a Erp"
* Processazione e invio dati performance CMO, spostamento del metodo schedulato "Odl – Invio dati performance CMO"
* Invio notifiche generali, spostamento del metodo schedulato "Notifiche stati raggiungibilità meter Enel"
(#46961  #loadprofiles #workorder #scheduler #virtualservice #reti)
- [Added] Importazioni anagrafiche: aggiunta funzionalità di importazione e controllo chiavi meter (#45586)
- [Added] Servizio virtuale "MDM - Telegestione". Task gestiti:
* Validazione e processazione nuovi processi, spostamento del metodo schedulato "Odl - Validazione e creazione comandi"
* Workflow processi, spostamento del metodo schedulato "Gestione Odl WorkFlow"
* Gestione processi scaduti, spostamento del metodo schedulato "Gestione ordini di lavoro scaduti"
* Procedure massive dei processi, spostamento del metodo schedulato "Ordini di lavoro applicazione procedure di aggiornamento massivo"
* Importazione comandi di processi da tabella esterna, spostamento del metodo schedulato "Odl – Importazione esito comandi"
* Workflow comandi stand-alone, spostamento del metodo schedulato "Comandi stand-alone – Forza elaborazione"
(#46960  #workorder #scheduler #virtualservice #command)
- [Changed] Processi: aggiornamento procedura di validazione processi compatibile con installazioni multicore  (#46960  #workorder #scheduler #virtualservice) 
- [Changed] Processi: aggiornamento procedura di importazione comandi di processi da tabella esterna compatibile con installazioni multicore (#46960  #workorder #scheduler #virtualservice)  
- [Changed] Servizio virtuale "MDM - Misure": aggiunti task
* "Prevalidazione curve"
* "Sblocco curve incomplete per cut-off" (esportazione a plugin EIP.MCDM)
(#46743  #scheduler #virtualservice #loadprofiles)
- [Changed] Servizio virtuale "MDM - Misure": aggiunto task "Letture: Prevalidazione" (#46744  #scheduler #virtualservice #reading)
- [Changed] Pagina di configurazione dei servizi virtuali: servizi virtuali divisi in usercontrols  (#virtualservice)  
- [Added] Servizio virtuale "MDM - Connettore Enel TB - Invio richieste (SENDER)" per invio comandi multi-core con ricerca dati su database (#45179 #virtualservice #eneltb #sac)
- [Changed] Enel Two BEAT: Reso obsoleto Servizio virtuale di invio comandi alimentato da scheduler "Odl - Invio comandi a Hes", rinominata label in "MDM - Connettore Enel TB - Invio richieste (OBSOLETO, da utilizzare con scheduler invio comandi)" (#45179 #virtualservice #eneltb #sac)
- [Changed] Comandi/Processi: adeguamento delle operazioni massive di aggiornamento dati specifici per comandi inviati/non inviabili/rifiutati (#45179 #sac #command #workorder)
- [Added]  Diagnostica dispositivi: aggiunto riferimento Ticket SAC in tabella delle comunicazioni dei dispositivi (M_ICOMD/M_ECOMD) 
- [Added]  Processi: aggiornata configurazione di default, con aggiunta della capacitiva immessa, in comandi di riprogrammazione misure a seguito di posa misuratore (#47739 #workorder #loadprofiles)
- [Added]  Servizio virtuale "MDM - Misure": in task "Prevalidazione curve" aggiunta la gestione di tutte le 6 grandezze quartorarie (#47739 #loadprofiles)
- [Changed]  Ottimizzazione query di ricerca per pagine grafico curve e curve di TAMM (#47430)
- [Added]  Framework: aggiunte API per creazione e dispatch notifiche multi-plugin (#47601)
- [Added]  Tobin: aggiunte API per ricerca dizionari: "protocolli sac", "voci menu TAMM", "comuni" (#47968 #48420 #hpa)
- [Added] Allarmi: API di configurazione allarmi di tipo dipositivo, eventi e misura (#47463) 
- [Added]  Allarmi: aggiunte API per ricerca ed esportazione report degli allarmi scattati (#47464)
- [Added]  Allarmi: aggiunte API per ricerca dettaglio allarme scattato (#47465)
- [Added] Pagina Allarmi: filtro Stato di risoluzione (#49185)
- [Added]  Configurazioni interne: aggiunto parametro presenza plugin EIP.MCDM in configurazione azienda (#48033)
- [Changed]  Servizi virtuali: aggiornati tutti i delay di default (#48161 #virtualservice)
- [Changed] API di generazione report ordini di lavoro (processi): aggiunta descrizione cumulativa dello stato delle tre fasi (#48103 #workorder #report)
- [Changed] Ottimizzazione query ribaltamento M_ILPQ => M_ILPDE: sostituiti valori fissi con parametri (#47994 #loadprofile)
- [Changed] Ottimizzazione query calcolo statistiche campagna (M_CAM): sostituiti valori fissi con parametri + indice (#47994 #workorder)
- [Changed] Tool jmsClient: aggiunti parametri in app.config per Url (ProviderUrl) e coda di invio (RequestQueue) (#eneltb #tools)
- [Added] Enel Two BEAT: Enter Meter Install ed Update, versione XSD 1.3: gestione campo "Technology" con valore fisso "ST" per meter 2G Italia (#48987 #eneltb)
- [Added] Configurazione parametri di default aziendali di Processi/Comandi: gestione "Tipologia connessione di rete" e "Codice cliente alternativo" (#48891 #workorder #workforceorder #enel)
- [Added] Processi locali e attività in campo Tamm Mobile su meter Enel Trifase: gestione parametri "Tipologia connessione di rete" e "tensione di rete" in odl locali di sostituzione e posa, inclusa importazione massiva attività in campo da file, e comandi di tipo Enter Meter Install vers. 1.3 (#48891 #workorder #workforceorder #enel)
- [Added] Processi locali, Telegestione e attività in campo Tamm Mobile su meter Enel: gestione parametro "Codice cliente alternativo" in CMO locali, inclusa importazione massiva attività in campo da file, e telegestione (#48891 #workorder #workforceorder #enel)
- [Fixed] Processi locali CMO su meter Enel: generazione comando Enter Meter Update, in stato fallito, in caso di assenza dell'esito dell'attività in campo Tamm Mobile (#49047 #workorder #enel)
- [Added] Servizio virtuale Telegestione - Schedulazione "Aggiornamento massivo ordini di lavoro pendenti": aggiunta procedura massiva di impostazione dello stato di un processo "In corso" per processi in stato "Nuovo" ma con fase di esecuzione "In corso" o esitata (#49104 #workorder) 
- [Changed] Processi e Campagne: aggiornata procedura di creazione comandi con gestione chiave duplicata (#49104 #45665 #workorder) 
- [Changed] Processi - Comando di riprogrammazione misure a seguito di posa misuratore: aggiornata configurazione delle curve di carico con aggiunta di Energia Reattiva Induttiva Esportata e Energia Reattiva Capacitiva Esportata in meter 1G e 2G monodirezionali e bidirezionali (#49169 #workorder #enel)
- [Added] Servizio virtuale "MDM - Diagnostica dispositivi": aggiunto Task "Aggiornamento stato test di comunicazioni pendenti" per gestione test scaduti  (#49112 #virtualservice)
- [Added] Protocollo SAC Terranova LANDISGYR_IEC62056 (#49148 #sac)
- [Changed] Servizio virtuale "MDM - Interazione SAC Terranova" (HESMGT). Unificati task di Creazione anagrafiche ed Aggiornamento anagrafiche (#virtualservice #sac)
- [Changed] Trigger Creazione anagrafica SAC e Aggiornamento anagrafica SAC: gestione propedeuticità trigger Configurazione SAC (#sac)
- [Fixed] Dati dispositivo: valorizzazione del campo "Origine" (TSRC) nei dati con strategia "Storico" in tabella dei dati correnti del dispositivo (M_IDEDC) (#49343 #devicedata)
- [Changed] Enel Two BEAT - Servi virtuali di ricezione dati: aggiornata procedura di rielaborazione periodica dei messaggi che sono stati acquisiti dalle code ma persistiti su filesystem perchè la procedura è andata in errore. La strategia è stata aggiornata in modo che i messaggi non inseribili in database per assenza di connessione vengano persistiti su filesystem e periodicamente rielaborati, mentre i messaggi non inseribili per errore di parsing/validazione vengano spostati su apposite cartelle "rejected". (#49371 #49051 #eneltb) 
- [Changed] Procedure di elaborazione dati (Servivi virtuali e scheduler): aggiornato calcolo dei Processing tag (PTAG) per univocità multi-macchina/procedure
- [Added] Test di comunicazione: aggiunta gestione "Access Server" e "Indirizzo fisico" (gestione Multidrop) (#47426 #49346 #sac) 
- [Changed] Framework di compilazione .NET 4.7.2
- [Added] Modifica tecnica - Gestione campi con data massima "formato Reti" di lunghezza 8 (99999999) in campi di lunghezza maggiore (es. 12) (#49611)
- [Changed] Tipo grandezza lettura: reso obsoleto il tipo "Energia attiva importata istantanea", mantenendone la gestione per compatibilità con sac Terranova (vedi meter JANZ), ma rimosso dalle risorse esposte a TAMM (#reading #49668)
- [Fixed] Enel Two BEAT - Curve di carico: corretta la valorizzazione del totalizzatore complessivo nelle grandezze di tipo "Picchi di potenza attiva immessa" provenienti da Publish LP (M_ILPQ.VTOT con TYPQ = 'PPQ') (#enel #loadprofile)
- [Added] Moduli commerciali Tamm Mobile: aggiunta gestione del modulo commerciale "R-GMB14 RETIAMM MOBILE – RMB - Acquisizione, salvataggio e upload dati del misuratore" (#49888 #tammmobile) 
- [Added] Moduli commerciali Tamm Mobile: aggiunta gestione del modulo commerciale "R-EMB1 RETIAMM MOBILE - RMB - Gestione GME protocollo IEC62056-21 Media e Alta Tensione" (#49888 #tammmobile) 
- [Added] Moduli commerciali Tamm Mobile: aggiunta gestione del modulo commerciale "R-EMB3 RETIAMM MOBILE - RMB - Gestione GME protocollo DLMS e IEC62056-21 Mode E - Media e Alta Tensione" (#49888 #tammmobile) 
- [Changed] Invio curve a Reti Energia (plugin MDMM): esclusione GME (#49911 #loadprofile)
- [Added] Moduli commerciali Tamm Mobile: aggiunta gestione del modulo commerciale "R-HMB14 RETIAMM MOBILE – RMB - Acquisizione, salvataggio e upload dati del misuratore H2O" (#49888 #tammmobile) 
- [Added] Moduli commerciali Tamm Mobile: aggiunta gestione del modulo commerciale "R-EMB14 RETIAMM MOBILE – RMB - Acquisizione, salvataggio e upload dati del misuratore GME" (#49888 #tammmobile) 
- [Added] Moduli commerciali Tamm Mobile: aggiunta gestione del modulo commerciale "R-EMB14E RETIAMM MOBILE – RMB - Acquisizione, salvataggio e upload dati del misuratore BT 1G e 2G" (#49888 #tammmobile) 

### 3.1.36.0 (2022-11-22)
###### Dipendenze: EIP 4.1.4.4, TAMM 1.1.23, VDAT TBD, Reti TBD, TAMM Mobile 4.0.14.0
___

- [Fixed] Scheduler invio curve a plugin MDMM: aggiornamento procedura e query di marcatura elementi da inviare (plugin MDMM) (#49050 #loadprofile)
- [Changed] API di richiesta esportazione curve on demand per MDMM: aggiornamento query per sblocco elementi indipendentemente dal valore del tag di processazione (plugin MDMM) (#49050 #loadprofile)


### 3.1.35.0 (2022-10-03)
###### Dipendenze: EIP 4.1.4.4, TAMM 1.1.23, VDAT TBD, Reti TBD, TAMM Mobile 4.0.14.0
___

- [Changed] ottimizzazione query marcatura curve quartorarie da inviare a Reti Energia (plugin MDMM) (#48034 #loadprofile)


### 3.1.34.0 (2022-08-03)
###### Dipendenze: EIP 4.1.4.4, TAMM 1.1.23, VDAT TBD, Reti TBD, TAMM Mobile 4.0.14.0
___

- [Fixed] valorizzazione ReceivingDate da curve provenienti da EnelTwoBeat

### 3.1.33.0 (2022-07-18)
###### Dipendenze: EIP 4.1.4.4, TAMM 1.1.23, VDAT TBD, Reti TBD, TAMM Mobile 4.0.14.0
___

- [Added] Tabelle per estensione "core" RETI M_MSEEX (estensione MSE) ed M_MMUEX (estensione MMU) (#43770, #43769, #reti)
- [Added] Tabelle per gestione trigger: M_TRIG ed M_TRIGH (#43770, #43769)
- [Removed] Rotta Web Api non implementata: web/devices (#44321)
- [Removed] Rimossa gestione anagrafiche SAC (Terranova) servizi Gas ed Acqua (attualmente non implementati) (#44321)
- [Removed] Rimossa tabella M_MSEHASH per allineamento con SAC (Terranova) tramite hash. Adesso gestita da M_TRIG (#43770)  
- [Added] Tabella M_SCFG: configurazioni specifiche plugin MDM, con retrocompatibilità CFGNEG (#43611)
- [Added] Servizio virtuale "MDM - Interazione SAC Terranova" (HESMGT). Task gestiti: 
* sincronizzazione protocolli abilitati + creazione anagrafiche
* sincronizzazione protocolli abilitati + aggiornamento anagrafiche
(#44321 #46283 #46555 #virtualservice #sac)
- [Added] Servizio virtuale "MDM - Gestione trigger" (TRGMST). Task gestiti:
* pulizia marker
(#43770 #virtualservice)
- [Added] Servizio virtuale "MDM - Anagrafiche" (MSFMGT). Task gestiti: 
* sincronizzazione magazzino misuratori (MSE) con tabella di estensione MDM (M_MSEEX)
* sincronizzazione pose misuratori (MMU) con tabella di estensione MDM (M_MMUEX)
* elaborazione trigger calcolo plugin SAC
(#43770 #virtualservice #reti #sac)
- [Changed] Servizio virtuale "MDM - Diagnostica dispositivi" (DIAGOPE). Aggiunti task:
* calcolo statistiche comunicazioni giornaliere
* elaborazione trigger finestre di chiamata attese - pulizia (M_MSEEX.DTXLYCOMD)
* elaborazione trigger finestre di chiamata attese - calcolo (M_XLYCOMD)
(#44322 #virtualservice #trasmissioni) 
- [Changed] Pagina portale EIP configurazione parametri (#44614 #virtualservice #eip)
- [Added] Web Api per pagina Trasmissioni Mensili (#43221 #trasmissioni)
- [Changed] TMMP: ripristino automatico delle licenze Tamm Mobile scadute (#44486 #tammmobile)
- [Added] TMMP: abilitata Web Api per generazione report attività in campo, incluse le misure recuperate da Tamm Mobile (#41747 #tammmobile #workforceorder)
- [Changed] TMMP: aggiornata Web Api di ricerca attività in campo con "Note attività" (#35946 #tammmobile #workforceorder)
- [Changed] Applicato pattern marcatura righe per importazione letture da tabella di frontiera (M_EREA) (#44939 #reading)
- [Removed] Reso obsoleto metodo scheduler Importazione letture (#44939 #reading #scheduler)
- [Added] Servizio virtuale "MDM - Misure" (MEAS). Task gestiti:
* importazione letture
* importazione curve quartorarie
(#44939, #44937 #virtualservice #reading #loadprofile)
- [Added] Informazioni di health per i servizi virtuali (#45073)
- [Added] Incrementato limite di pdm importabili in creazione campagna (#45139)
- [Added] Dati PdM: aggiunto campo tipo sorgente (Letta/Assunta) e tipo Dato "Configurazione finestra di chiamata" (#44295)
- [Added] Rotta Web Api per importazione curve quartorarie da Hes (#44937 #loadprofile #sac)
- [Changed] Applicato pattern marcatura righe per importazione curve quartorarie da tabella di frontiera (M_ELPQ) (#44937 #loadprofile)
- [Added] Pagina portale EIP di visualizzazione delle informazioni di health (#45130)
- [Added] Spostato in servizio virtuale l'invio delle letture a CDM (#45122)
- [Added] Processi e Campagne: attivato Processo/Campagna di tipo "Configurazione finestre di chiamata" per servizio Elettrico e HES Terranova (#44295 #workorder)
- [Added] Comandi: abilitati comandi "Sincro clock forzata", "Recupero curva parziale per sostituzione meter" e "Forza chiamata" per servizio Elettrico e HES Terranova (#44295 #command)
- [Changed] Adeguamento rotta web api Comandi, Letture e Curve di carico interfaccia Hes (#hes #reading #loadprofile #command)
- [Added] Test di comunicazione: aggiunte API per richiesta, verifica e ricerca test di comunicazione servizio Elettrico (#45412)
- [Added] Aggiunta rotta webapi per recupero versione backend plugin da visualizzare nel frontend (#45495)
- [Added] Aggiunto comando di riprogrammazione lingua in importazione massiva (#45874)
- [Added] Aggiunta rotta per recupero Hes plugins in modalità search (#45678)
- [Added] Accorpamento ruoli Produzione e Produzione Fotovoltaica (#45970)
- [Changed] Trasmissioni Mensili: modificata query di ricerca (#46293)



### 3.1.32.0 (2022-03-24)
###### Dipendenze: TAMM 1.1.22, EIP 4.1.4.4, VDAT 1841 , Reti 5.0.523.03, Tamm Mobile 4.0.14.0
___

- [Added] Generale: cambiata rotta per il recupero delle risorse 'HesProtocolCode'
- [Added] Eventi:  Aggiunti filtri di ricerca marca-modello, codice normalizzato e msg costruttore (#43406)
- [Added] Configuratore dei servizi virtuali 
- [Added] Ribaltamento fasce su EIP.MCDM: implementato motore di ribaltamento configurazione fasce sviluppato sviluppato da MCDM (#cdm #tariff)
- [Added] Implementazione bulk insert e motore di importazione delle interruzioni (VIRO) 
- [Added] Interruzioni: Web api per pagina interruzioni (VIRO) 
- [Fixed] Report custom: corretta visibilità su Web API della proprietà RawQuery per richiesta report custom 
- [Fixed] Scheduler Commissioning/Data messa in servizio 2G/CMO Performance: aggiunto metodo di pulizia marker "bloccati" 
- [Fixed] Segnalazioni SonarQube 
- [Added] Dizionario Costruttori Sac 
- [Changed] Generale: rinominati filtri di ricerca per protocollo sac, introdotta localizzazione del protocollo 
- [Added] Comandi: aggiunto parsing Xml VVRO response e publish , aggiornato XSD e aggiunto invio variazioni voltaggio verso plugin EIP.MDMW (#eneltb #command)
- [Added] Eventi: aggiunte Web API per ricezione eventi da HES (#deviceevent)
- [Added] Servizi virtuali: aggiunto servizio virtuale di diagnostica con ribaltamento eventi e dati dispositivo da tabella di frontiera (#virtualservice #deviceevent #devicedata)
- [Added] Ottimizzazione servizi virtuali 
- [Added] Modifica query ribaltamento MDMM per richiesta UDC 
- [Added] Controller per pagina diagnostica eventi 
- [Added] Emulatore server chiavi Enel TB 
- [Added] Parametri dispositivo: aggiunta Origine dato (Presunto/Letto) (#devicedata #43612)
- [Added] Servizi virtuali Enel TB: aggiunti servizi virtuali per un totale di 3 istanze in ascolto su server 1, 3 istanze in ascolto su server 2 per LP, RRO, DC (#eneltb #43673)
- [Changed] Processi: aggiornamento dettaglio errore processo di tipo lettura totalizzatori (RRO) con dettaglio errore del comando (#workorder #eneltb #42927)
- [Changed] Processi: aggiornamento regola di valorizzazione data di esecuzione locale in comandi remoti di allineamento anagrafica hes (priorità a data esecuzione locale fornita da ERP) (#workorder #43696)
- [Added] Generale: troncamento campi di diagnostica (varie tabelle, campi UPS ed UCS) alla lunghezza massima consentita su DB (#43522)
- [Added] Servizi virtuali – log configurazione applicata all’avvio del servizio virtuale
- [Changed] Fix segnalazione errore pagina Parametri
- [Changed] Parametri dispositivo - Mappatura Xml Publish Commissioning da Enel TB: campi Data ultimo aggiornamento e Data lettura parametro (#eneltb #devicedata)
- [Fix] Fix query che inibisce l’invio spontaneo da parte di TAMM per le curve relative ai punti di prelevo 2G passati al trattamento MCDM
- [Added] Aggiunte risorse mancati


### 3.1.31.0 (2021-12-24)
###### Dipendenze: TAMM 1.1.20, VDAT 1823 , Reti 5.0.521.03, Tamm Mobile 4.0.14.0
___

- [Changed] Modifica tecnica: Introduzione pattern asincroni (@gbondi #disposing)
- [Changed] Ribaltamento curve a plugin EIP.MCDM: aggiornamento condizione di ribaltamento vincolata a misuratori con periodi aperti (@gzannerini #cdm)
- [Changed] Creazione anagrafica meter: rimossa condizione di obbligatorietà Plugin SAC (@lvallini)
- [Changed] Impostazioni applicative: aggiunta configurazione di default fasce personalizzate in sezione Impostazioni comandi (@lvallini #workorder #workforceorder #command)
- [Added] Tamm Mobile: aggiunti log di ricerca chiavi di sicurezza dei meter (@gtarsi @acallori #tammmobile)
- [Changed] Tamm Mobile: modifica Web API per ricerca log Tamm Mobile (@gtarsi @acallori #tammmobile)
- [Fixed] Tamm Mobile: corretto mapping dell'id dispositivo generato dalla TSM nei log delle licenze (@acallori #tammmobile)
- [Added] Processi: aggiunto comando di Riprogrammazione tariffe in processo di riprogrammazione dispositivo (@acallori #workorder #eneltb #tariff)
- [Changed] Processi: aggiunta gestione configurazione Fasce personalizzate in tutti i CMO remoti (@acallori @gzannerini #workorder #eneltb #tariff)
- [Added] Processi: aggiunta archiviazione configurazione Fasce per PdM in processi locali e telegestione (@acallori @lmagistrato #workorder #tariff)
- [Added] Servizi virtuali: aggiunto servizio virtuale per integrazione con EIP.MCDM (@lmagistrato #cdm)
- [Added] Ribaltamento fasce su EIP.MCDM: aggiunto funzionalità di ribaltamento configurazione fasce per PdM in servizio virtuale EIP.MCDM (@lmagistrato #cdm #tariff)
- [Changed] Ribaltamento curve a plugin EIP.MCDM: aggiunta funzionalità in servizio virtuale EIP.MCDM (@lmagistrato #cdm)
- [Added] Impostazioni applicative: gestione configurazione fasce personalizzate per azienda (@lvallini #workorder #command #tariff)
- [Added] interfaccia Web API Erp: aggiunta rotta per ricerca configurazione fasce su specifico PdM (@lvallini @acallori #tariff)
- [Changed] Configurazione SAC: modificato formato features in sac primario/secondario per versioning code Enel TB (@gzannerini #eneltb) 
- [Changed] Enel TB: aggiunto versioning di request/response/publish (@gzannerini #eneltb) 
- [Added] Enel TB: aggiunta gestione publish commissioning versione 1.1 (@gzannerini #eneltb)
- [Changed] Ribaltamento curve a plugin EIP.MCDM: rimosso filtro per utenze con contratto aperto. Viene valutata la sola presenza di una posa aperta (@gzannerini #cdm)
- [Changed] Enel TB: aggiunto parametro WeeklyTOUId in richiesta fasce personalizzate (@acallori #eneltb #tariff)
- [Added] Attività in campo: aggiunta gestione fasce in importazione massiva (@lvallini)
- [Added] Processi locali/Attività in campo Tamm Mobile: aggiornato Odl con programmazione fasce personalizzate (@acallori #workorder #workforceorder #tammmobile #tariff)
- [Added] Curve: calcolo consumi aggregati per fasce rotte curva giornaliera e mensile (@lmagistrato #loadprofile  #tariff)
- [Added] Processi: invio comando di riprogrammazione misure in processi di tipo Attivazione e Riprogrammazione dispositivo, con comando riprogramazzione dispositivo, in caso di cambio direzionalità (@acallori #workorder)
- [Changed] Dizionari: aggiornamento risorse per portale web (@lvallini)
- [Added] Gestione dispositivi Getis con identificativo 'X' (@acallori  #eneltb #tammmobile)
- [Added] Gestione dispositivi Gesis con identificativo 'Y' (@acallori  #eneltb #tammmobile)

### 3.1.30.0 (2021-10-01)
###### Dipendenze: TAMM 1.1.18, VDAT 1781 , Reti 5.0.517.02, Tamm Mobile 4.0.13.0
___

- [Changed] Servizi virtuali: ottimizzazione servizio di gestione operazioni massive (importazione dati)

### 3.1.29.0 (2021-09-30)
###### Dipendenze: TAMM 1.1.18, VDAT TBD , Reti TBD, Tamm Mobile 4.0.13.0
___

- [Changed] Performance CMO: salvataggio json risposta anche in caso di esito positivo
- [Added] Servizi virtuali: aggiunto servizio di gestione operazioni massive (importazione dati) (@lmagistrato @vallini @callori  @bondì)
- [Added] Attività in campo: aggiunta importazione massiva (@lmagistrato @vallini @callori  @bondì)


### 3.1.28.0 (2021-08-16)
###### Dipendenze: TAMM 1.1.17, VDAT1739 , Reti 5.0.511.07, Tamm Mobile 4.0.13.0
___

- [Fixed] Curve: query filtro Enel 2G (@lmagistrato)
- [Changed] NuGet: esposizione comandi per SAC (@bondi)
- [Added] Processi: aggiunto processo di tipo Sostituzione senza riprogrammazione (@callori #workorder)


### 3.1.27.0 (2021-07-21)
###### Dipendenze: TAMM 1.1.10 o superiori, VDAT1739 , Reti 5.0.511.07
___

- [Changed] Attività in campo Tamm Mobile: invio comunicazione a SAC vincolato all'esecuzione del comando dell'attività correlata (@callori #workforceorder)
- [Added] Attività in campo Tamm Mobile: esposizione Web API per reset di una comunicazione a SAC in stato negativo (@callori #workforceorder)
- [Changed] Curve: aggiunto filtro per categoria meter elettrico applicabile in Web API di ricerca curve e grafico curve  (@lmagistrato #loadprofile)


### 3.1.26.0 (2021-07-16)
###### Dipendenze: TAMM 1.1.10 o superiori, VDAT1739 , Reti 5.0.511.07
___

- [Changed] Esposizione astrazioni Erp per SAC Terranova (@callori, @bondi)
- [Added] Enel TB: aggiunta generazione notifiche stati raggiungibilità da coda commissioning (@callori #eneltb)
- [Added] Scheduler: aggiunto scheduler per invio stati raggiungibilità a plugin MDMM (@callori #mdmm)


### 3.1.25.0 (2021-06-28)
###### Dipendenze: 
___

- [Changed] Totalizzatori servizio elettrico: aggiornata gestione dei picchi inviati da ERP in processi locali  (@callori #workorder)
- [Added] Totalizzatori servizio elettrico: calcolo totale picchi come massimo delle 6 fasce su valori provenienti da processi telegestione e locali (erp e tamm mobile) (@callori #workorder #eneltb)
- [Changed] Invio esito processo telegestione a MDMW: gestita nuova proprietà "Data lettura" esposta in Web Api MDMW con data di riferimento della lettura associata ad un comando (@callori #workorder)
- [Changed] Processi: utilizzo "Data installazione" e "Data rimozione", fornita da Erp in processi locali, in comandi di creazione/rimozione anagrafica Hes Enel TB in assenza di data esecuzione Tamm Mobile (@callori #workorder #eneltb)


### 3.1.24.0 (2021-05-25)
###### Dipendenze: 
___

- [Fixed] Report personalizzati: fixata procedura di generazione report custom (@bondi @magistrato #report)
- [Added] Report personalizzati: esposta Web API per creazione report custom con origine dati sconosciuta(vedi EIP.MCDM) (@callori @bondi #report #cdm)
- [Added] Impostazioni applicative: esposta Web API per test ricerca chiavi di sicurezza eseguibile da solo utente ADMIN (@callori #tammmobile)
- [Added] Comandi: aggiunto scheduler per invio esito comandi stand-alone a ERP (abilitato invio a MDMW) (@callori #command)
- [Added] EnelTwoBeat: aggiunta estrazione dati VIRO (@callori #command #eneltb)
- [Added] Pagina Processi/Dettaglio campagna: aggiunta creazione report (@tarsi #workorder)

### 3.1.23.0 (06/05/2021)
###### Dipendenze: TAMM 1.1.10 o superiori
___

- [Changed] Account: adeguamento lunghezza username alla massima consentita da tabelle URA (16) (@callori #account)


### 3.1.22.0 (29/04/2021)
###### Dipendenze: TAMM 1.1.10, Reti 5.0.509.02 (VDAT1704)

___

- [Changed] Account: Admin modificabile solo da altro Admin e solo nella lista di operatori collegati (@callori #account)
- [Changed] Account: aggiornata procedura di creazione/modifica account compatibilmente con funzionalità EIP.AUTH (@callori #account)
- [Added] Account: aggiunta funzionalità cambio username e password per autenticazioni Form (@callori #account)
- [Added] Account: aggiornamento data ultimo accesso account e gestione flag di stato account per login eseguite da portale web (@callori #account)
- [Changed] Account: adeguamento lunghezza username alla massima consentita da EIP.AUTH (255) (@callori #account)

### 3.1.21.0 (14/04/2021)
- [Changed] Nome coda Publish Viro: jms/foreign/PublishSpotViroDataExternalQueue (@zannerini #eneltb)
- [Added] Comando di riprogrammazione misure: aggiunta gestione default Company code (@callori #command #workorder)

### 3.1.18.0 (01/04/2021)
- [Added] Comandi/EnelTwoBeat: aggiunta gestione comandi Lettura interruzioni (@callori @zannerini #command #eneltb)
- [Changed] Processi/Comandi: aggiornati parametri di default aziende per processi/attività in campo/comandi telegestione e locali Tamm Mobile(@callori #workorder #workforceorder #command #tammmobile #eneltb)
- [Changed] Processi/Comandi: attivazione parametri di default presenti nel db per processi/attività in campo/comandi telegestione e locali Tamm Mobile(@callori #workorder #workforceorder #command #tammmobile #eneltb)
- [Changed] Comandi/EnelTwoBeat: aggiunta gestione company code in tutti i comandi , parametrizzabile da db (@callori @zannerini #command #eneltb)

### 3.1.17.0 (19/03/2021)
- [Added] Modifica Globale - Comandi: aggiunte web api e scheduler per gestione comandi stand-alone (@callori #command)
- [Added] EnelTwoBeat: aggiunta gestione comandi LVN (@zannerini #command #eneltb)
- [Added] Modifica Globale - Processi/Comandi: aggiornati parametri di default aziende per processi/attività in campo/comandi telegestione e locali Tamm Mobile(@callori #workorder #workforceorder #command #tammmobile #eneltb)

### 3.1.16.0 (13/03/2021)
- [Changed] Processi/Comandi/Attività in campo: configurazioni sac centralizzate in tabella plugin (@callori #workorder #workforceorder)
- [Changed] Enel TB: configurazioni ws e code acquisite da tabella plugin (@callori #eneltb)
- [Changed] Processi/Attività in campo: salvataggio letture periodo di fatturazione provenienti da esito Tamm Mobile (@callori #workforceorder #tammmobile #reading)
- [Changed] Dettaglio azienda/ Download Tamm Mobile: aggiornato calcolatore AppId, rimossa configurazione manuale da pagina azienda (@callori #tammmobile)
- [Changed] Download chiavi meter Enel: recupero Dns Identity da certificato server (@gzannerini #tammmobile #eneltb)

### 3.1.15.0 (19/02/2021)
- [Fixed] Processi/Comandi: fixata ricerca del SAC di default per azienda non primaria (@callori #workorder #workforceorder)

### 3.1.14.0 (19/02/2021)
- [Changed] Processi: programmazione misure (messaggi EnterLoadProfile Enel TB) differenziata per bidirezinalità POD (@callori #workorder #eneltb)
- [Changed] Processi/Comandi: aggiornamento reference WS Sac Terranova per richiesta comando con ticket generato da MDM (@tarsi #workorder)
- [Changed] Globale: adeguamenti per gestione multi-azienda di account, operatori, profili, aziende, profili aziendali (@callori)
- [Fixed] Attività in campo: mantenuto riferimento attività collegata in caso di aggiornamento attività (@callori #workforceorder)
- [Changed] Attività in campo: processazione esito locale e invio comunicazioni a Enel TB ordinate per data esecuzione locale (@callori #workforceorder)
- [Changed] Enel TB: aggiornamento mapping grandezze DC (@callori #eneltb)
- [Changed] Permessi: abilitata modifica dei permessi account (@callori)
- [Added] Licenze Tamm Mobile: aggiunta gestione Id dipositivo (@callori #tammmobile)
- [Changed] Attività in campo: rimosse letture senza timestamp estratte da esito Tamm Mobile (@callori #tammmobile)
- [Changed] Download chiavi meter: aggiornamento parametrizzazioni (ws sicuro Enel) tabella di configurazione plugin HES (@gzannerini, 33675)
- [Changed] Pagina di configurazione EIP.MDM : rimossa configurazione URL ws chiavi (@gzannerini, 33675)
- [Changed] UT: applicata configurazione di non parallelismo (@gbondi @gzannerini @acallori)
- [Added] Download chiavi meter Enel: integrazione Ws sicuro Enel (@gzannerini, 33675 #tammmobile #eneltb)
- [Changed] Totalizzatori: modificata procedura di ribaltamento letture in tabella elaborate (@lmagistrato)
- [Changed] Totalizzatori: aggiunti scheduler per parallelizzazione procedure di validazione e ribaltamento letture in tabella elaborate (@lmagistrato @bondi @callori)
- [Changed] Curve: ottimizzazione procedura di ribaltamento curve soggette a cut off in tabella elaborate (@lmagistrato)
- [Changed] Curve: aggiunti scheduler per parallelizzazione procedure di validazione e ribaltamento curve in tabella elaborate (@lmagistrato @bondi @callori)


### 3.1.13.0 (20/01/2021)
- [Fixed] Enel TB: fix sul caricamento della configurazione e gestione della connection key della singola azienda (@callori @bondi #eneltb)

### 3.1.12.0 (17/12/2020)
- [Changed] Processi: ottimizzazione Web api di ricerca (@callori #workorder)
- [Changed] Daily closure: normalizzazione data e ora proveniente da Enel TB (@callori #eneltb)

-----------------------------------------
### 3.1.11.0 (09/12/2020)
- [Added] Attività in campo: aggiunti log attività  (@callori #workforceorder)
- [Added] Attività in campo: aggiunte  Note BO, Note in campo e data di scadenza  (@callori #workforceorder)
- [Added] Attività in campo: aggiunte Web API per upload pratiche create in campo  (@callori #workforceorder)
- [Changed] Curve: Api interfaccia Web (TAMM) con possibilità di cercare le curve solo per le utenze che hanno un meter installato alla data di riferimento (@gtarsi #loadprofile)
- [Added] Scheduler: aggiunto scheduler manager licenze Tamm Mobile (@tarsi #tammmobile)
- [Changed] Richiesta licenza Tamm Mobile: attivazione licenza vincolata alla presenza del modulo commerciale T-XMMP001 (@callori #tammmobile)
- [Added] Attività in campo: data di scadenza in Web Api di ricerca  (@callori #workforceorder)
- [Changed] Processi: calcolo lettura Totale, se nulla, in pratiche locali (@callori #workorder)
- [Added] Attività in campo: valorizzazione data esito attività locale anche in caso di annullamento pratica (@callori #workforceorder)
- [Added] Attività in campo: log in caso di annullamento esecuzione locale (@callori #workforceorder)

-----------------------------------------
### 3.1.10.0 (12/11/2020)
- [Fixed] Attività in campo: blocco creazione attività in caso di assenza chiave di sicurezza del dispositivo (@callori #workforceorder)

-----------------------------------------
### 3.1.9.0 (11/11/2020)
- [Fixed] Profilazione: fixata la lista di voci di menu abilitate in caso di permesso superuser (@callori @cioara)
- [Added] Attività in campo: workflow completo attività  (@callori #workforceorder)
- [Added] Modifica Globale - Scheduler: uscita da scheduler in caso di assenza di connessione (@callori @bondi)
- [Fixed] Totalizzatori: applicata conversione in kW in fase di ribaltamento su tabella delle letture elaborate (@callori)
- [Fixed] Curve: rimossa divisione dei campioni in fase di ribaltamento su tabella delle curve elaborate (@callori)

-----------------------------------------
### 3.1.7.0 (30/10/2020)
- [Changed] Profilazione: sbloccata la gestione dei permessi di tipo Mobile (@callori #tammmobile)
- [Added] Profilazione Tamm Mobile: aggiunta Web API per download profilazione Tamm Mobile (@callori #tammmobile)
- [Fixed] Anagrafiche operatori Tamm Mobile: rimossi duplicati in caso di operatore agganciato a più account dello stesso profilo aziendale (@callori #tammmobile)
- [Added] Processi: aggiunto comando di Programmazione display in processo di Riprogrammazione dispositivo (@callori #workorder)
- [Fixed] Data di programmazione 2G: corretto il parsing del formato della data proveniente da DB (@callori)
- [Changed] Campagne: adeguamento gestione massiva processi (@callori #workorder)
- [Changed] Campagne - Processi: adeguamento processo di lettura dati con strategia "Mdm e poi device" e "Solo device" (@callori #workorder)
- [Changed] Processi: abilitazione richiesta ordini locali in interfaccia massiva (@callori #workorder)
- [Changed] Processi: associazione ticket-comando in fase di creazione comandi  (@callori #workorder)
- [Changed] Processi: applicazione pattern multi-core in scheduler di validazione e creazione comandi  (@callori #workorder)
- [Changed] Scheduler: aggiornamento procedura di ribaltamento totalizzatori su tabella delle letture elaborate  (@magistrato)
- [Changed] Moduli commerciali: aggiornamento procedura di estrazione dello stato di attivazione dei moduli commerciali (@zannerini)
- [Added] Configurazioni azienda: aggiunta Web API per ricerca/aggiornamento configurazioni sw (@cioara)
- [Added] Attività in campo: aggiunte Web API per ricerca/aggiornamento attività in campo in interfacce Web e Wfm (@callori @zannerini @magistrato #workforceorder)
- [Changed] Modifica Globale - Profili: caricamento dei permessi "Mobile" per profili "Web" (@gtarsi #swfeature #swprofile)
- [Changed] Modifica Globale - Aziende: creazione operatore e profilo di default in fase di creazine azienda(@zannerini)
- [Fixed] Curve: rimossa la divisione per 4 nelle curve (giornaliere e mensili) (@gzannerini #39799)
- [Fixed] Curve: ricerca totalizzatore associato alla curva (@gtarsi #loadprofile)

-----------------------------------------

### 3.1.6.0 (13/10/2020)
- [Changed] Modifica Globale - Processi: modificato default per parametro SupplyContractStartDate in CMO++ Enel TB (@callori #eneltb)


-----------------------------------------

### 3.1.5.0 (13/10/2020)
- [Added] Modifica Globale - Processi: aggiunta gestione CMO++ Enel TB (@zannerini @callori #workorder #eneltb)
- [Added] Modifica Globale - Totalizzatori: aggiunta proprietà "Origine del dato" per tipizzazione letture (@callori)
- [Added] Modifica Globale - Scheduler: aggiunto scheduler per ribaltamento letture da raw a tabella elaborated (@magistrato)
- [Added] Modifica Globale - Web API - Curve: aggiunte Web API per richiesta re-invio curve in interfaccia Erp (@magistrato)
- [Added] Processi: aggiornate interfacce e validazioni dei contenuti specializzati in strategia elettrici 2G (@callori)
- [Changed] Daily closures: aggiornamento metodo di mapping xml come da ultima specifica Enel TB (@gzannerini #30293 #eneltb)
- [Fixed] Load profile: fixato parsing Xml PublishLP Enel TB in assenza di campioni (@gzannerini #30203 #eneltb)
- [Changed] Modifica Globale - Curve di carico: modificate Web API per visualizzare grafico (@gtarsi #loadprofile)
- [Fixed] Modifica Globale - Tamm Mobile Management Portal: modificate logiche di assegnazione e log licenze (@callori #tammmobile)
- [Fixed] Modifica Globale - Processi: fixata ricerca plugin di destinazione comando in odl di installazione senza misuratore posato (@callori #workorder)
- [Added] Modifica Globale - Enel TB: gestione Load Profile nel giorno di passaggio da ora legale ad ora solare (attualmente solo Italia). (@gzannerini #30631 #eneltb)
- [Fixed] Modifica Globale - Processi: fixata impostazione valori di default in comandi di Creazione anagrafica (Enter meter install Enel TB) di processi di Sostituzine non pianificata (@callori #workorder)

-----------------------------------------
### 3.1.4.0 (09/09/2020)
- [Fixed] Modifica Globale - Scheduler - Invio dati programmazione 2G: totalizzatori convertiti in kW (@callori)
- [Changed] Totalizzatori: impostata tipo di lettura "Chiusura mese" in tutti i totalizzatori relativi a Publish RRO Enel TB e "Istantanea" in Publish CMO (@callori #eneltb)


-----------------------------------------
### 3.1.3.0 (26/08/2020)
- [Changed] Curve: aggiornamento route Web API per gestione grafico in nuova pagina Curve di TAMM (@gtarsi @callori #loadprofile)
- [Changed] Servizi virtuali: aggiornamento risorse dei servizi virtuali, aggiunto prefisso MDM (@callori #eneltb)
- [Fixed] Curve: ottimizzazione query (@gtarsi #loadprofile)
- [Fixed] Modifica Globale - Scheduler - Invio dati programmazione 2G: aggiornamento query di calcolo notifica (@zannerini)
- [Changed] Permessi: aggiornamento strategia per gestione operatori e  profili con permesso ADM (@callori @bondi)
- [Added] Totalizzatori: aggiunto scheduler di workflow con calcolo prevalidazione base e ribaltamento su tabella delle letture elaborate (@magistrato)

-----------------------------------------
### 3.1.2.0 (24/07/2020)

- [Changed] Processi - Comandi: aggiunto log di invio comando solo a seguito dell'effettivo invio nelle code Enel TB (@callori @bondi #eneltb)
- [Changed] Processi - Comandi: aggiunta di un comando da inviare verso Enel TB solo se non ancora accodato (@callori @bondi #eneltb)
- [Fixed] Processi: fixata duplicazione degli ordini di lavoro in presenza di più comandi e/o log con lo stesso timestamp (@callori #workorder)

-----------------------------------------
### 3.1.1.0 (20/07/2020) (ATTENZIONE: aggiornare script)

- [Added] Modifica Globale - Curve di carico: aggiunta Web API per pagina TAMM "Curve" (@gtarsi #loadprofile)
- [Added] Modifica Globale - Curve di carico: aggiunta Web API per informazioni generali sulla curva di carico (versioni) (@gtarsi #loadprofile)
- [Changed] Modifica Globale - Curve di carico: modificate Web API per gestione esito prevalidazione (@gtarsi #loadprofile)
- [Added] Modifica Globale - Impostazioni Plugin: aggiunti settaggi per comunicazione con plugin EIP.RETI (@gzannerini #29186)
- [Added] Modifica Globale - Scheduler: aggiunto scheduler per invio dati performance CMO a plugin EIP.RETI (@gzannerini #29186)
- [Added] Modifica Globale - Processi: aggiunta colonna "Data esecuzione" in tabella M_PROCD.DTEX (@gzannerini #29186 #workorder)
- [Added] Modifica Globale - Processi: aggiunta Durata di un processo in Web API interfaccia web (@gzannerini #29331 #workorder)

-----------------------------------------
### 3.1.0.0 (ATTENZIONE: aggiornare script)

- [Changed] Gestione delle colonne del database di tipo stringa differenziando fra Unicode e Ansi (default Ansi) (@bondi @callori #26032)
- [Added] Processi: aggiunto comando di Programmazione lingua in processo di Riprogrammazione dispositivo (@callori @zannerini #28920)
- [Changed] Processi: aggiornato Enel TB EnterCMORequest.xsd e EnterCMOResponse.xsd alla versione 1.1 (@gzannerini #28920 #eneltb)
- [Changed] Globale: progetto EIP.MDM cross-platform (@bondi)
- [Added] Processi: gestione default PEGI code e Messaggi Display per Odl Elettrici Enel (@callori)
- [Added] Curve: aggiunto scheduler di workflow con calcolo prevalidazione base e ribaltamento su tabella delle curve elaborate  (@lmagistrato @gzannerini #28965 #28912)
- [Added] Curve: aggiunto calcolo campioni Validi, Invalidi, Nulli e volume aggregato in tabella di frontiera (@gzannerini @lmagistrato #28911)
- [Added] Permessi: aggiornamento Web Api dei permessi di un profilo (@cioara)
- [Changed] Processi: aggiornato codice calendario di default in strategia 2G servizio elettrico (@callori)

-----------------------------------------
### 3.0.17.1-prerelease (ATTENZIONE: aggiornare script)

-----------------------------------------
### 3.0.17.0 (25/05/2020) (ATTENZIONE: aggiornare script)

- [Changed] Interfaccia WEB API per richiesta Odl in modalità CMO/CMO++ (@callori #workorder)
- [Changed] Creazione Odl Tamm Mobile in modalità CMO/CMO++ (@callori #workorder)
- [Fixed] Aggiornamento numero civico di un dettaglio anagrafica Pdm(@gtarsi #spid)
- [Fixed] Aggiornamento stato contratto di un dettaglio anagrafica Pdm(@gtarsi #spid)
- [Added] Programmazione 2G: aggiunto scheduler di invio dati programmazione 2G a plugin MDMW (@gzannerini #28358)
- [Added] Profilo aziendale: "scollegamento" di una azienda solo se nessun operatore dell'azienda è attualmente collegato ad un account dello stesso profilo aziendale  (@gzannerini #26385)

-----------------------------------------
###  3.0.16.0 (25/05/2020)

- [Changed] Compatibilità con formato json Camel Case  (@bondi)

-----------------------------------------
###  3.0.15.0 (05/05/2020) (ATTENZIONE: compatibile a partire da VDAT1547)

- [Added] Ricerca operatori non collegati a profilo aziendale: aggiunto filtro id azienda (@callori)
- [Added] Dati dipositivo: aggiunte risorse localizzate delle unità di misura (@callori)
- [Changed] Registro comunicazioni: aggiornati tipi di dato per statistiche trasmissione (pacchetti e bytes tx/rx) (@callori)
- [Added] Comandi: aggiunta gestione chiave misuratore, data creazione comando, tracciato (e url) inviato/ricevuto a/da sac (@callori #workorder #command)
- [Added] Modifica tecnica – Odl di installazione: aggiunto aggiornamento del processo con matricola e chiave del misuratore posato dopo la ricezione dell’esito locale da parte di MDMW (@callori #workorder)
- [Added] Odl: aggiunto log attività di generazione chiavi di sicurezza per attività locali (@callori #workorder)
- [Added] Nuovo odl: possibilità di recupero odl esistente non ancora concluso, a partire da id richiesta e codice erp, in fase di richiesta nuovo odl (@callori #workorder)
- [Added] Consuntivazione odl locale: possibilità di consuntivare un odl locale già scaduto (@callori #workorder)
- [Added] Consuntivazione odl locale: possibilità di consuntivare un odl locale senza esito Tamm Mobile (@callori #workorder)
- [Fixed] Enter meter/LP: fixato salvataggio xml di risposta in caso di esito negativo (@callori #workorder #eneltb)
- [Fixed] Enter meter/LP: fixato estrazione dettaglio errore in caso di esito negativo (@callori #workorder #eneltb)
- [Changed] Nuovo Odl locale: creazione comandi in fase di creazione Odl (@callori #workorder)
- [Fixed] Odl sostituzione oppotunista: fixato mancanza di comandi in fase di consuntivazione da Erp (@callori #workorder)

-----------------------------------------
###  3.0.13.0 (15/04/2020)

- [Added] Globale: aggiunta gestione alla Web API delle risorse Tamm dei plugin (@callori)
- [Changed] Login: bonificato flag di stato, eliminate le voci duplicate (@callori)
- [Fixed] Gestione operatori: creazione operatore con dati di default compatibili con Reti (@callori #reti)
- [Fixed] Gestione operatori: nuova rotta custom tamm per aggiornamento operatore con i soli dati gestiti da Tamm (@tarsi @callori #reti)
- [Fixed] Gestione operatori: rimossa rotta per cancellazione operatore (@callori #reti)
- [Added] Log: aggiunta proprietà CleanId in classi interne dei comandi e degli odl per scrittura in file di log (@callori)
- [Added] Log: aggiunti tag specifici nei log relativi alla ricerca chiavi per tamm mobile (@callori)
- [Added]  Processi: aggiunto comando MeasurementReprogramming per programmazione Load Profiles + Daily Closures, sostituisce LoadProfilesReprogramming (@acallori @gzannerini #26776 #workorder)
- [Changed] Enumerato MdmReadingMeasureType: rinominati valori per picchi di energia attiva, aggiunti picchi per reattiva induttiva e reattiva capacitiva (prelievo e scambio) (@gzannerini #26775)
- [Added] Publish Daily Closures: mapping picchi di reattiva induttiva e reattiva capacitiva (prelievo e scambio) (@gzannerini #26775)
- [Added] Globale: implementata richiesta di cambio password (@callori #eip.auth)

-----------------------------------------
###  3.0.12.0 (09/04/2020)
- [Fixed] Adeguamento a breaking change di EIP sulla rimozione delle connessioni di istanza (@gbondi, @gzannerini)

-----------------------------------------
###  3.0.11.0 (27/03/2020)
- [Fixed] Comando di aggiornamento firmware in odl di riprogramazzione: fixato codice esterno (@callori #workorder)
- [Added] Globale: Web API per gestione dati dispositivo con informazioni estese (@gtarsi #deviceData)
- [Added] Globale: aggiunta gestione alla Web API delle risorse Tamm dei codici dei dati dispostivo (@gtarsi #deviceData)
- [Added] Globale: aggiunto odl specifico Tamm Mobile in Web Api estese degli Odl (@callori #workorder)
- [Added] Enel TB: nuovo servizio virtuale per acquisizione messaggi da code TB di publish Daily Closures (server 1 and server 2) e salvataggio letture in tabella esterna (@gzannerini #eneltb #26775)
- [Added] Globale: aggiunta codifica modello Enel GESIS con carattere J (@callori)
- [Added] Globale: ottimizzata query per ricerca dati dispositivo (@gtarsi #devicedata)
- [Added] Globale: script menu pagina analisi parametri (@gtarsi #devicedata)
- [Added] Globale: aggiornati script db con indice KSE in tabella MMU (@gtarsi #db)
- [Fixed] Modifica tecnica: fixato metdo di ricerca moduli sw attivi per azienda (@callori)
- [Added] Informazioni sui comandi locali: aggiunti contenuti richiesta/esito applicativo Tamm Mobile (@callori #workorder)
- [Added] Globale: aggiunte Web API delle comunicazioni Hes - Dispositivi (@gtarsi #devicecommunication)
- [Fixed] Modifica tecnica: minor fix su Web API dati dei dispositivi (@gtarsi #devicedata)
- [Added] Globale: aggiunto filtro per servizio in Web API anagrafiche firmware (@gtarsi #firmware)
- [Fixed] Modifica tecnica: corretto mapping del codice errore salvato nel dettaglio dello stato del processo (@callori #workorder)
- [Changed] Creazione anagrafica firmware: aggiunto verifica esistenza plugin di Tipo Terranova per l'azienda a cui è associato il firmware (@gtarsi #firmware)
- [Fixed] Enel TB: verifica del servizio associato all'odl in accodamento comandi da inviare a Enel TB (@callori #workorder #eneltb)
- [Added] Dati dispositivo: aggiunta proprietà "Tipo dato grezzo" in Web API dati dispositivo (@callori #devicedata)
- [Changed] Scadenza ordini di lavoro locali: aggiornata a 40 gg la soglia di scadenza a partire dalla data di scadenza impostata nella richiesta dell'odl (@callori #workorder)
- [Fixed] Ordini di lavoro: impostazione  descrizione operatore di default in caso di richiesta con stringa vuota (@callori #workorder)
- [Added] Comunicazioni: aggiunte dispositivi sconosciuti in Web API "extended" (@callori #devicecommunication)
- [Fixed] Assegnata validità per le curve di carico nel futuro con valore (@gtarsi #loadProfile)
- [Fixed] Enel TB: gestione Load Profile nel giorno di passaggio da ora solare ad ora legale (attualmente solo Italia). I campioni a partire dal 9° in poi vengono shiftati di 4 posizioni (l'ora che va dalle 02:00 AM alle 03:00 AM non esiste) (@gzannerini #27446 #eneltb)

-----------------------------------------
###  3.0.10.0 (10/03/2020)
- [Fixed] Scheduler invio curve di carico: fixata estrazione marcatura curve da inviare a MDMM (@gzannerini #loadprofiles)

-----------------------------------------
###  3.0.9.0 (09/03/2020)
- [Fixed] Scheduler invio curve di carico: aggiunta nel file di log serializzazione JSON inviato verso MDMM a fini di diagnostica (@gzannerini #loadprofiles)

-----------------------------------------
###  3.0.8.0 (03/03/2020)
- [Fixed] Scheduler invio curve di carico: fixata estrazione marcatura curve da inviare a MDMM, reintrodotta mappatura KAPI e KASI (@gzannerini #loadprofiles)

-----------------------------------------
###  3.0.7.0 (03/03/2020)
- [Fixed] Scheduler invio curve di carico: fixata estrazione marcatura curve da inviare a MDMM tenendo in considerazione gli aggiornamenti di curva su singoli canali (@gzannerini #loadprofiles)

-----------------------------------------
###  3.0.6.1 (02/03/2020)
- [Fixed] Scheduler invio curve di carico: fixata estrazione marcatura curve da inviare a MDMM tenendo in considerazione i POD di scambio (@gzannerini #loadprofiles)

-----------------------------------------
###  3.0.6.0 (25/02/2020)

- [Changed] ottimizzazione: rimosse TrnEnum da classi "Buffered", "Internal" e mapping Enel TB (@gzannerini #25163 #eneltb)
- [Fixed] Scheduler invio curve di carico: re-invio a MDMM di tutti i canali di un campione anche se l'aggiornamento ricevuto riguarda un solo canale (@gzannerini #loadprofiles)
- [Added] Scheduler invio curve di carico: applicato filtro per IDN (@gzannerini #loadprofiles)
- [Added] Globale: WEB API interfaccia sac per importazione statistiche di comunicazione SAC - dispositivo (@gzannerini)
- [Added] Globale: WEB API interfaccia web per statistiche di comunicazione SAC - dispositivo (@gtarsi)
- [Added] Globale: scheduler di importazione statistiche di comunicazione SAC - dispositivo da tabella di frontiera (@lmagistrato)
- [Added] Modifica tecnica: aggiunta procedura di popolamento della tabella dei dati correnti di un dispositivo in procedura di ribaltamento dati dispositivo da tabella di frontiera (@lmagistrato)
- [Added] Globale: Web API per gestione Device Data (@gtarsi #deviceData)
- [Added] Globale: Web API per gestione Device Data Corrente (@gtarsi #deviceData)
- [Changed] Modifica tecnica: code review parziale delle risorse delle licenze Tamm Mobile (@sandoval #tammmobile)
- [Added] Globale: Metodo schedulato per gestione Firmware con HES (@gtarsi #firmware)
- [Added] Globale: Web API per gestione Firmware (@gtarsi #firmware)
- [Added] Globale: Aggiunto nuovo codice per odl di Sostituzione non pianificata (@gbondi #workorder)
- [Added] Globale: Gestione odl Sostituzione non pianificata (@callori #workorder)
- [Added] Globale: presenza chiavi in presa in carico richieste Odl locale (@callori #workorder) 
- [Changed] Modifica tecnica: odl di riprogrammazione dispositivo gas con comando di aggiornamento fw (@callori #workorder)
- [Changed] Modifica tecnica: Applicazione algoritmo di Commissioning alle sole aziende che hanno abilitato il modulo tecnico "CON1" (@gzannerini #26549)
- [Changed] Modifica tecnica: applicato pattern Multicore e salvataggio data invio campioni a scheduler invio curve di carico a ERP
- [Changed] Modifica tecnica: applicato sblocco invio curve di carico a MDMM mediante verifica modulo tecnico "CON1"
- [Added] Enel TB: test methods per validazione XML (@gzannerini @ldiana #eneltb)
- [Fixed] Modifica tecnica: aggiornata validazione dispositivo - pdm per odl di Sostituzione non pianificata (@callori #workorder)

-----------------------------------------
###  3.0.5.0 (12/02/2020)

- [Fixed] Fixato Enel TB xml - M_JMSLOG mapping (@gzannerini)
- [Fixed] Filtro utente in Web Api licenze tamm Mobile (@tarsi)
- [Fixed] Fixata ricerca anagrafica meter con marca/modello (@callori)
- [Fixed] Dettaglio curve di carico: fixato mapping Validity "Invalid" (@gzannerini #loadprofile)
- [Changed] Abilitata la ricerca multipla per i filtri "matricola", "punto di misura" e "ID richiesta" degli Odl (@lmagistrato #workorder)
- [Added] Nuovo servizio virtuale per acquisizione messaggi da code TB AcquireCommissioning (@zannerini)
- [Added] Calcolo ed invio informazioni di Commissioning a plugin MDMM (@zannerini)
- [Added] Scheduler di importazioni dati dispositivo da tabella di frontiera (@magistrato)
- [Changed] Aggiornata codifica del bit di validità curve dei campioni inviati a plugin MDMM (@callori #loadprofile)
- [Changed] Web Api per gestione licenze Tamm Mobile (@sandoval #tammmobile)

-----------------------------------------
###  3.0.4.0 (24/01/2020)

- [Fixed] Salvataggio su db di un odl in modalità locale solo se la richiesta supera la validazione completa (@callori #workorder)
- [Fixed] Fixato metodo di upload allegati (@gzannerini)
- [Added] Aggiunto il filtro "sorgente esterna" sulle rotte di ricerca curve di carico aggregate giornaliere (@gtarsi #loadprofile)
- [Fixed] Refactoring rotta API Load Profile (@gtarsi #loadprofile)
- [Changed] Salvataggio nuova codifica del bit di validità curve dei campioni provenienti da Enel TB (@gzannerini)
- [Added] Pagina configurazione plugin su portale EIP. Configurazioni gestite per singola azienda: Enel BEAT Url,EIP Mode per comunicazione con plugin MDMM ed MDMW (@gzannerini #23756)
- [Added] Aggiunti i filtri "marca", "modello", "protocollo" alla classe filtro delle curve di carico aggreate mensile e giornaliere (@gtarsi #loadprofile) 
- [Added] Aggiunti i filtri "marca", "modello", "protocollo" alla classe filtro delle letture (@gtarsi #reading)
- [Added] Aggiunta la data di ricezione su MDM nelle letture in uscita su WebApi (@gtarsi #reading)
- [Added] Aggiunti i filtri "marca", "modello", "protocollo", "riferimento esterno" alla classe filtro degli ordini di lavoro (@gtarsi #workorder)
- [Changed] Allineamento dto CommandInfo al modello MDM: un solo stato del comando, altri aggiornamenti minori(@gtarsi #workorder
- [Added] Recupero esito Tamm Mobile direttamente da esito comando locale in caso di perdita contenuto esterno del processo (@callori #workorder)
- [Added] Ripristino transazione in salvataggio esito odl locale (@callori #workorder)
- [Added] Prevenzione deadlock su tabelle M_PROC e M_PROCD dovuto a settaggio di default TORM su tipi nvarchar (@callori #workorder)
- [Fixed] Impostazione data di esecuzione in comandi di tipo Enter Meter Update e Dismiss Enel TB come da data di esecuzione odl Tamm Mobile (@callori #workorder #eneltb)
- [Fixed] Impostazione dell'id richiesta di default in caso di assenza nella richiesta Odl (@callori #workorder #eneltb)
- [Fixed] Ricerca plugin per matricola oppure per punto di misura se matricola non disponibile (@callori #workorder)
- [Added] Aggiornamento dati misuratore in Odl Installazione a seguito di un comando in locale con esito positivo (@callori #workorder)

-----------------------------------------
###  3.0.3.0 (08/01/2020)

- [Changed] Aggiornato a 40 il numero di giorni di validità di default di un token SMPR (@callori #workorder)
- [Changed] Valorizzazione dell'esito della notifica di un Odl a plugin MDMW mediante HttpStatusCode  (@callori #workorder)
- [Added] Test method per parsing elemento lpSample contenuto in una Publish Load Profile (@gzannerini)
- [Added] Test method per verifica invio notifica di un Odl a plugin MDMW (@gzannerini)

-----------------------------------------
###  3.0.2.0 (19/12/2019)

- [Added] Aggiornamento API curve di carico su interfaccia web (@gtarsi #loadprofile)
- [Fixed] Aggiornamento valori curve di carico su API interfaccia Web (@gtarsi #loadprofile)
- [Changed] Aggiornata codifica del bit di validità curve dei campioni provenienti da Enel TB (@callori #eneltb)

-----------------------------------------
###  3.0.1.2 (04/11/2019))

- [Fixed] Corretta impostazione di default End date in comandi TB di programmazione curve di carico

-----------------------------------------
###  3.0.1.1 (04/11/2019)

- [Fixed] Corretta unità di misura delle curve di carico inviate a MDMM (@zannerini #scheduler)
- [Changed] Ottimizzazione procedura scheduler di importazione curve di carico da tabella di frontiera (@magistrato #scheduler)
- [Fixed] Query per estrazione voci di menu accessibili nel portale web (@magistrato #web)
- [Added] Ricerca account: abilitato filtraggio username in modalità StartsWith e Like (@cioara @callori #account)

-----------------------------------------
###  3.0.1.0 (19/11/2019)

- [Changed] Rimosso vincolo di obbligatorietà dell'esito Tamm Mobile su esito pratiche locali di recupero letture fornito da Erp (@callori #workorder)

-----------------------------------------
###  3.0.0.101 (13/11/2019)

- [Fixed] Interfaccia di creazione odl massivi: proprietà IsSuccess settata correttamente al variare del numero di processi creati con successo rispetto al totale della richiesta  (@callori #workorder)
- [Changed] Aggiornamento strategia di annullamento odl locale: annullabile sempre purché non sia stato ricevuto esito locale  (@callori #workorder)
- [Added] Implementato comando di Reset diagnostica per Odl di riprogrammazione dispositivo in modalità esecuzione locale (@callori #workorder)
- [Changed] Aggiornamento query di update massivo Odl locali di recupero letture per evitare deadlock (@callori #workorder)
- [Fixed] Impostazione dello stato di un Odl locale di recupero letture dipendente dallo stato dell'esecuzione (@callori #workorder)
- [Added] Repository comandi: metodo di ricerca comandi di uno specifico Odl (@callori #workorder)
- [Fixed] Enel TB: impostazione del parametro maxProducedPower in kW nelle richieste di CMO (@callori #workorder #eneltb)
- [Added] Odl Tamm Mobile: aggiornato metodo di creazione odl di recupero letture per ricerche di tipo "Totalizzatori correnti" (@callori #workorder)
- [Fixed] Reso nullabile l'ultimo log di un Odl (@callori #workorder)
- [Added] Aggiunto criterio di ricerca di tipo "Totalizzatori correnti" per Odl di recupero letture (@callori #workorder)
[Removed] Rimossa gestione campo UTSTA.FCC (@callori #workorder)

[//]:------------------TEMPLATE---------------
[//]:###  X.X.X.X (dd/mm/yyyy)

[//]:- [Added|Changed|Removed|Fixed] Descrizione  (@cognomedeveloper #idkanboard)

-----------------------------------------