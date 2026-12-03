
#nullable enable

namespace Deepgram.Realtime
{
    /// <summary>
    /// Deepgram TTS model. Aura models (version v1) use the aura-* voices; Flux TTS (version v2) uses the flux-{voice}-{language} voices (e.g. flux-alexis-en). Defaults to flux-kit-en when agent.speak is omitted.
    /// </summary>
    public enum DeepgramSpeakProviderModel
    {
        /// <summary>
        ///
        /// </summary>
        Aura2AlvaroEs,
        /// <summary>
        ///
        /// </summary>
        Aura2AmaltheaEn,
        /// <summary>
        ///
        /// </summary>
        Aura2AndromedaEn,
        /// <summary>
        ///
        /// </summary>
        Aura2ApolloEn,
        /// <summary>
        ///
        /// </summary>
        Aura2AquilaEs,
        /// <summary>
        ///
        /// </summary>
        Aura2ArcasEn,
        /// <summary>
        ///
        /// </summary>
        Aura2AriesEn,
        /// <summary>
        ///
        /// </summary>
        Aura2AsteriaEn,
        /// <summary>
        ///
        /// </summary>
        Aura2AthenaEn,
        /// <summary>
        ///
        /// </summary>
        Aura2AtlasEn,
        /// <summary>
        ///
        /// </summary>
        Aura2AuroraEn,
        /// <summary>
        ///
        /// </summary>
        Aura2CallistaEn,
        /// <summary>
        ///
        /// </summary>
        Aura2CarinaEs,
        /// <summary>
        ///
        /// </summary>
        Aura2CelesteEs,
        /// <summary>
        ///
        /// </summary>
        Aura2CoraEn,
        /// <summary>
        ///
        /// </summary>
        Aura2CordeliaEn,
        /// <summary>
        ///
        /// </summary>
        Aura2DeliaEn,
        /// <summary>
        ///
        /// </summary>
        Aura2DianaEs,
        /// <summary>
        ///
        /// </summary>
        Aura2DracoEn,
        /// <summary>
        ///
        /// </summary>
        Aura2ElectraEn,
        /// <summary>
        ///
        /// </summary>
        Aura2EstrellaEs,
        /// <summary>
        ///
        /// </summary>
        Aura2HarmoniaEn,
        /// <summary>
        ///
        /// </summary>
        Aura2HelenaEn,
        /// <summary>
        ///
        /// </summary>
        Aura2HeraEn,
        /// <summary>
        ///
        /// </summary>
        Aura2HermesEn,
        /// <summary>
        ///
        /// </summary>
        Aura2HyperionEn,
        /// <summary>
        ///
        /// </summary>
        Aura2IrisEn,
        /// <summary>
        ///
        /// </summary>
        Aura2JanusEn,
        /// <summary>
        ///
        /// </summary>
        Aura2JavierEs,
        /// <summary>
        ///
        /// </summary>
        Aura2JunoEn,
        /// <summary>
        ///
        /// </summary>
        Aura2JupiterEn,
        /// <summary>
        ///
        /// </summary>
        Aura2LunaEn,
        /// <summary>
        ///
        /// </summary>
        Aura2MarsEn,
        /// <summary>
        ///
        /// </summary>
        Aura2MinervaEn,
        /// <summary>
        ///
        /// </summary>
        Aura2NeptuneEn,
        /// <summary>
        ///
        /// </summary>
        Aura2NestorEs,
        /// <summary>
        ///
        /// </summary>
        Aura2OdysseusEn,
        /// <summary>
        ///
        /// </summary>
        Aura2OpheliaEn,
        /// <summary>
        ///
        /// </summary>
        Aura2OrionEn,
        /// <summary>
        ///
        /// </summary>
        Aura2OrpheusEn,
        /// <summary>
        ///
        /// </summary>
        Aura2PandoraEn,
        /// <summary>
        ///
        /// </summary>
        Aura2PhoebeEn,
        /// <summary>
        ///
        /// </summary>
        Aura2PlutoEn,
        /// <summary>
        ///
        /// </summary>
        Aura2SaturnEn,
        /// <summary>
        ///
        /// </summary>
        Aura2SelenaEs,
        /// <summary>
        ///
        /// </summary>
        Aura2SeleneEn,
        /// <summary>
        ///
        /// </summary>
        Aura2SirioEs,
        /// <summary>
        ///
        /// </summary>
        Aura2ThaliaEn,
        /// <summary>
        ///
        /// </summary>
        Aura2TheiaEn,
        /// <summary>
        ///
        /// </summary>
        Aura2VestaEn,
        /// <summary>
        ///
        /// </summary>
        Aura2ZeusEn,
        /// <summary>
        ///
        /// </summary>
        AuraAngusEn,
        /// <summary>
        ///
        /// </summary>
        AuraArcasEn,
        /// <summary>
        ///
        /// </summary>
        AuraAsteriaEn,
        /// <summary>
        ///
        /// </summary>
        AuraAthenaEn,
        /// <summary>
        ///
        /// </summary>
        AuraHeliosEn,
        /// <summary>
        ///
        /// </summary>
        AuraHeraEn,
        /// <summary>
        ///
        /// </summary>
        AuraLunaEn,
        /// <summary>
        ///
        /// </summary>
        AuraOrionEn,
        /// <summary>
        ///
        /// </summary>
        AuraOrpheusEn,
        /// <summary>
        ///
        /// </summary>
        AuraPerseusEn,
        /// <summary>
        ///
        /// </summary>
        AuraStellaEn,
        /// <summary>
        ///
        /// </summary>
        AuraZeusEn,
        /// <summary>
        ///
        /// </summary>
        FluxAfsanaBn,
        /// <summary>
        ///
        /// </summary>
        FluxAgneseLv,
        /// <summary>
        ///
        /// </summary>
        FluxAinaEs,
        /// <summary>
        ///
        /// </summary>
        FluxAishaEn,
        /// <summary>
        ///
        /// </summary>
        FluxAjayHi,
        /// <summary>
        ///
        /// </summary>
        FluxAlexisEn,
        /// <summary>
        ///
        /// </summary>
        FluxAlfredoEs,
        /// <summary>
        ///
        /// </summary>
        FluxAliciaEn,
        /// <summary>
        ///
        /// </summary>
        FluxAlmaEn,
        /// <summary>
        ///
        /// </summary>
        FluxAmaEn,
        /// <summary>
        ///
        /// </summary>
        FluxAmbreenUr,
        /// <summary>
        ///
        /// </summary>
        FluxAndreiRu,
        /// <summary>
        ///
        /// </summary>
        FluxAngelaIt,
        /// <summary>
        ///
        /// </summary>
        FluxAnjaliHi,
        /// <summary>
        ///
        /// </summary>
        FluxAnoukNl,
        /// <summary>
        ///
        /// </summary>
        FluxArjunHi,
        /// <summary>
        ///
        /// </summary>
        FluxArnaudFr,
        /// <summary>
        ///
        /// </summary>
        FluxArturPt,
        /// <summary>
        ///
        /// </summary>
        FluxAruzhanEn,
        /// <summary>
        ///
        /// </summary>
        FluxAxelSv,
        /// <summary>
        ///
        /// </summary>
        FluxAyanaEn,
        /// <summary>
        ///
        /// </summary>
        FluxAyumiJa,
        /// <summary>
        ///
        /// </summary>
        FluxBartoszPl,
        /// <summary>
        ///
        /// </summary>
        FluxBenceHu,
        /// <summary>
        ///
        /// </summary>
        FluxBeneditaPt,
        /// <summary>
        ///
        /// </summary>
        FluxBenjaminDe,
        /// <summary>
        ///
        /// </summary>
        FluxBenoitFr,
        /// <summary>
        ///
        /// </summary>
        FluxBhavnaGu,
        /// <summary>
        ///
        /// </summary>
        FluxBiancaPt,
        /// <summary>
        ///
        /// </summary>
        FluxBoZh,
        /// <summary>
        ///
        /// </summary>
        FluxBramNl,
        /// <summary>
        ///
        /// </summary>
        FluxBreeEn,
        /// <summary>
        ///
        /// </summary>
        FluxBrigitteFr,
        /// <summary>
        ///
        /// </summary>
        FluxBrittanyEn,
        /// <summary>
        ///
        /// </summary>
        FluxBrookeEn,
        /// <summary>
        ///
        /// </summary>
        FluxBruceEn,
        /// <summary>
        ///
        /// </summary>
        FluxBrunoPt,
        /// <summary>
        ///
        /// </summary>
        FluxBukolaEn,
        /// <summary>
        ///
        /// </summary>
        FluxCamilleFr,
        /// <summary>
        ///
        /// </summary>
        FluxCarmenEs,
        /// <summary>
        ///
        /// </summary>
        FluxCatarinaPt,
        /// <summary>
        ///
        /// </summary>
        FluxCeciliaEs,
        /// <summary>
        ///
        /// </summary>
        FluxCharlottaSv,
        /// <summary>
        ///
        /// </summary>
        FluxChiaraIt,
        /// <summary>
        ///
        /// </summary>
        FluxChiayingZh,
        /// <summary>
        ///
        /// </summary>
        FluxChloeFr,
        /// <summary>
        ///
        /// </summary>
        FluxChristianDe,
        /// <summary>
        ///
        /// </summary>
        FluxCiaraEn,
        /// <summary>
        ///
        /// </summary>
        FluxClaireEn,
        /// <summary>
        ///
        /// </summary>
        FluxClarkEn,
        /// <summary>
        ///
        /// </summary>
        FluxClaudiaPt,
        /// <summary>
        ///
        /// </summary>
        FluxCliffEn,
        /// <summary>
        ///
        /// </summary>
        FluxColeEn,
        /// <summary>
        ///
        /// </summary>
        FluxColinEn,
        /// <summary>
        ///
        /// </summary>
        FluxConorEn,
        /// <summary>
        ///
        /// </summary>
        FluxCosminRo,
        /// <summary>
        ///
        /// </summary>
        FluxDaliborHr,
        /// <summary>
        ///
        /// </summary>
        FluxDanijelaHr,
        /// <summary>
        ///
        /// </summary>
        FluxDawitEn,
        /// <summary>
        ///
        /// </summary>
        FluxDeclanEn,
        /// <summary>
        ///
        /// </summary>
        FluxDeepaEn,
        /// <summary>
        ///
        /// </summary>
        FluxDeepakEn,
        /// <summary>
        ///
        /// </summary>
        FluxDeniseEn,
        /// <summary>
        ///
        /// </summary>
        FluxDennisEn,
        /// <summary>
        ///
        /// </summary>
        FluxDenysUk,
        /// <summary>
        ///
        /// </summary>
        FluxDesislavaBg,
        /// <summary>
        ///
        /// </summary>
        FluxDevonEn,
        /// <summary>
        ///
        /// </summary>
        FluxDewiId,
        /// <summary>
        ///
        /// </summary>
        FluxDianeEn,
        /// <summary>
        ///
        /// </summary>
        FluxDilekTr,
        /// <summary>
        ///
        /// </summary>
        FluxDirkNl,
        /// <summary>
        ///
        /// </summary>
        FluxDivyaHi,
        /// <summary>
        ///
        /// </summary>
        FluxDomagojHr,
        /// <summary>
        ///
        /// </summary>
        FluxDominikaSk,
        /// <summary>
        ///
        /// </summary>
        FluxDonovanEn,
        /// <summary>
        ///
        /// </summary>
        FluxDouglasEn,
        /// <summary>
        ///
        /// </summary>
        FluxDrewEn,
        /// <summary>
        ///
        /// </summary>
        FluxDritaEn,
        /// <summary>
        ///
        /// </summary>
        FluxDuvanEs,
        /// <summary>
        ///
        /// </summary>
        FluxEcemTr,
        /// <summary>
        ///
        /// </summary>
        FluxEdgarsLv,
        /// <summary>
        ///
        /// </summary>
        FluxEduardoEs,
        /// <summary>
        ///
        /// </summary>
        FluxElijahEn,
        /// <summary>
        ///
        /// </summary>
        FluxEliseEn,
        /// <summary>
        ///
        /// </summary>
        FluxElmarieEn,
        /// <summary>
        ///
        /// </summary>
        FluxEmreTr,
        /// <summary>
        ///
        /// </summary>
        FluxErlendNo,
        /// <summary>
        ///
        /// </summary>
        FluxErnestoEs,
        /// <summary>
        ///
        /// </summary>
        FluxEspenNo,
        /// <summary>
        ///
        /// </summary>
        FluxEszterHu,
        /// <summary>
        ///
        /// </summary>
        FluxEunjiKo,
        /// <summary>
        ///
        /// </summary>
        FluxEwaPl,
        /// <summary>
        ///
        /// </summary>
        FluxFajarId,
        /// <summary>
        ///
        /// </summary>
        FluxFarahEn,
        /// <summary>
        ///
        /// </summary>
        FluxFedericoIt,
        /// <summary>
        ///
        /// </summary>
        FluxFernandaEs,
        /// <summary>
        ///
        /// </summary>
        FluxFiorellaEs,
        /// <summary>
        ///
        /// </summary>
        FluxFitriId,
        /// <summary>
        ///
        /// </summary>
        FluxFleurNl,
        /// <summary>
        ///
        /// </summary>
        FluxFlorenceEn,
        /// <summary>
        ///
        /// </summary>
        FluxFlorianFr,
        /// <summary>
        ///
        /// </summary>
        FluxFridaSv,
        /// <summary>
        ///
        /// </summary>
        FluxGemmaEn,
        /// <summary>
        ///
        /// </summary>
        FluxGerganaBg,
        /// <summary>
        ///
        /// </summary>
        FluxGinaEn,
        /// <summary>
        ///
        /// </summary>
        FluxGiorgioEn,
        /// <summary>
        ///
        /// </summary>
        FluxGiorgioIt,
        /// <summary>
        ///
        /// </summary>
        FluxGizemTr,
        /// <summary>
        ///
        /// </summary>
        FluxGodaLt,
        /// <summary>
        ///
        /// </summary>
        FluxGokulTa,
        /// <summary>
        ///
        /// </summary>
        FluxGregorSl,
        /// <summary>
        ///
        /// </summary>
        FluxGunelEn,
        /// <summary>
        ///
        /// </summary>
        FluxGustavoEs,
        /// <summary>
        ///
        /// </summary>
        FluxHalEn,
        /// <summary>
        ///
        /// </summary>
        FluxHaleyEn,
        /// <summary>
        ///
        /// </summary>
        FluxHannahEn,
        /// <summary>
        ///
        /// </summary>
        FluxHaoEn,
        /// <summary>
        ///
        /// </summary>
        FluxHaoranZh,
        /// <summary>
        ///
        /// </summary>
        FluxHarpreetEn,
        /// <summary>
        ///
        /// </summary>
        FluxHarrietEn,
        /// <summary>
        ///
        /// </summary>
        FluxHayatoJa,
        /// <summary>
        ///
        /// </summary>
        FluxHaziqMs,
        /// <summary>
        ///
        /// </summary>
        FluxHeatherEn,
        /// <summary>
        ///
        /// </summary>
        FluxHendrikEn,
        /// <summary>
        ///
        /// </summary>
        FluxHetalGu,
        /// <summary>
        ///
        /// </summary>
        FluxHoaEn,
        /// <summary>
        ///
        /// </summary>
        FluxHoaVi,
        /// <summary>
        ///
        /// </summary>
        FluxHollyEn,
        /// <summary>
        ///
        /// </summary>
        FluxHugoPt,
        /// <summary>
        ///
        /// </summary>
        FluxHyunwooKo,
        /// <summary>
        ///
        /// </summary>
        FluxIdaNo,
        /// <summary>
        ///
        /// </summary>
        FluxIngridEn,
        /// <summary>
        ///
        /// </summary>
        FluxIoanaRo,
        /// <summary>
        ///
        /// </summary>
        FluxIreneNl,
        /// <summary>
        ///
        /// </summary>
        FluxIshratBn,
        /// <summary>
        ///
        /// </summary>
        FluxIzzahMs,
        /// <summary>
        ///
        /// </summary>
        FluxJackEn,
        /// <summary>
        ///
        /// </summary>
        FluxJaimeEs,
        /// <summary>
        ///
        /// </summary>
        FluxJakubCs,
        /// <summary>
        ///
        /// </summary>
        FluxJamilaEn,
        /// <summary>
        ///
        /// </summary>
        FluxJanineDe,
        /// <summary>
        ///
        /// </summary>
        FluxJasnaHr,
        /// <summary>
        ///
        /// </summary>
        FluxJeromeTl,
        /// <summary>
        ///
        /// </summary>
        FluxJessEn,
        /// <summary>
        ///
        /// </summary>
        FluxJianZh,
        /// <summary>
        ///
        /// </summary>
        FluxJiayiEn,
        /// <summary>
        ///
        /// </summary>
        FluxJieZh,
        /// <summary>
        ///
        /// </summary>
        FluxJigneshGu,
        /// <summary>
        ///
        /// </summary>
        FluxJomarTl,
        /// <summary>
        ///
        /// </summary>
        FluxJordanEn,
        /// <summary>
        ///
        /// </summary>
        FluxJordiCa,
        /// <summary>
        ///
        /// </summary>
        FluxJosipaHr,
        /// <summary>
        ///
        /// </summary>
        FluxJuditCa,
        /// <summary>
        ///
        /// </summary>
        FluxJulienFr,
        /// <summary>
        ///
        /// </summary>
        FluxJurajSk,
        /// <summary>
        ///
        /// </summary>
        FluxJustynaPl,
        /// <summary>
        ///
        /// </summary>
        FluxJyotiHi,
        /// <summary>
        ///
        /// </summary>
        FluxKacperPl,
        /// <summary>
        ///
        /// </summary>
        FluxKaiEn,
        /// <summary>
        ///
        /// </summary>
        FluxKamranEn,
        /// <summary>
        ///
        /// </summary>
        FluxKarimEn,
        /// <summary>
        ///
        /// </summary>
        FluxKatjaSl,
        /// <summary>
        ///
        /// </summary>
        FluxKatyaEn,
        /// <summary>
        ///
        /// </summary>
        FluxKavyaTa,
        /// <summary>
        ///
        /// </summary>
        FluxKelseyEn,
        /// <summary>
        ///
        /// </summary>
        FluxKingaHu,
        /// <summary>
        ///
        /// </summary>
        FluxKirillRu,
        /// <summary>
        ///
        /// </summary>
        FluxKirsiFi,
        /// <summary>
        ///
        /// </summary>
        FluxKitEn,
        /// <summary>
        ///
        /// </summary>
        FluxKlaraEn,
        /// <summary>
        ///
        /// </summary>
        FluxKofiEn,
        /// <summary>
        ///
        /// </summary>
        FluxKonradPl,
        /// <summary>
        ///
        /// </summary>
        FluxKostasEl,
        /// <summary>
        ///
        /// </summary>
        FluxKristaEn,
        /// <summary>
        ///
        /// </summary>
        FluxKuanyuZh,
        /// <summary>
        ///
        /// </summary>
        FluxLeandroPt,
        /// <summary>
        ///
        /// </summary>
        FluxLeonEn,
        /// <summary>
        ///
        /// </summary>
        FluxLeonieDe,
        /// <summary>
        ///
        /// </summary>
        FluxLevanEn,
        /// <summary>
        ///
        /// </summary>
        FluxLiezelTl,
        /// <summary>
        ///
        /// </summary>
        FluxLijuanZh,
        /// <summary>
        ///
        /// </summary>
        FluxLorenaEn,
        /// <summary>
        ///
        /// </summary>
        FluxLotteNl,
        /// <summary>
        ///
        /// </summary>
        FluxLucieEn,
        /// <summary>
        ///
        /// </summary>
        FluxLudvigSv,
        /// <summary>
        ///
        /// </summary>
        FluxLukeEn,
        /// <summary>
        ///
        /// </summary>
        FluxLuukNl,
        /// <summary>
        ///
        /// </summary>
        FluxMadhuraEn,
        /// <summary>
        ///
        /// </summary>
        FluxMaeveEn,
        /// <summary>
        ///
        /// </summary>
        FluxMagdalenaDe,
        /// <summary>
        ///
        /// </summary>
        FluxMalalaiEn,
        /// <summary>
        ///
        /// </summary>
        FluxMamunBn,
        /// <summary>
        ///
        /// </summary>
        FluxManjunathKn,
        /// <summary>
        ///
        /// </summary>
        FluxManlokZh,
        /// <summary>
        ///
        /// </summary>
        FluxManziEn,
        /// <summary>
        ///
        /// </summary>
        FluxMarceloEn,
        /// <summary>
        ///
        /// </summary>
        FluxMarciaPt,
        /// <summary>
        ///
        /// </summary>
        FluxMarcusEn,
        /// <summary>
        ///
        /// </summary>
        FluxMargaretEn,
        /// <summary>
        ///
        /// </summary>
        FluxMarianaPt,
        /// <summary>
        ///
        /// </summary>
        FluxMartaPt,
        /// <summary>
        ///
        /// </summary>
        FluxMartinEs,
        /// <summary>
        ///
        /// </summary>
        FluxMateusPt,
        /// <summary>
        ///
        /// </summary>
        FluxMathieuFr,
        /// <summary>
        ///
        /// </summary>
        FluxMatteoIt,
        /// <summary>
        ///
        /// </summary>
        FluxMauricioEs,
        /// <summary>
        ///
        /// </summary>
        FluxMaximRu,
        /// <summary>
        ///
        /// </summary>
        FluxMayaEn,
        /// <summary>
        ///
        /// </summary>
        FluxMbaliEn,
        /// <summary>
        ///
        /// </summary>
        FluxMeenaEn,
        /// <summary>
        ///
        /// </summary>
        FluxMeghanEn,
        /// <summary>
        ///
        /// </summary>
        FluxMehmetTr,
        /// <summary>
        ///
        /// </summary>
        FluxMiguelPt,
        /// <summary>
        ///
        /// </summary>
        FluxMihaelaHr,
        /// <summary>
        ///
        /// </summary>
        FluxMikelEn,
        /// <summary>
        ///
        /// </summary>
        FluxMikhailRu,
        /// <summary>
        ///
        /// </summary>
        FluxMikyungKo,
        /// <summary>
        ///
        /// </summary>
        FluxMilesEn,
        /// <summary>
        ///
        /// </summary>
        FluxMinhVi,
        /// <summary>
        ///
        /// </summary>
        FluxMinjunKo,
        /// <summary>
        ///
        /// </summary>
        FluxModouEn,
        /// <summary>
        ///
        /// </summary>
        FluxMoniqueNl,
        /// <summary>
        ///
        /// </summary>
        FluxMoritzDe,
        /// <summary>
        ///
        /// </summary>
        FluxNadineDe,
        /// <summary>
        ///
        /// </summary>
        FluxNandiniEn,
        /// <summary>
        ///
        /// </summary>
        FluxNasreenEn,
        /// <summary>
        ///
        /// </summary>
        FluxNataliaRu,
        /// <summary>
        ///
        /// </summary>
        FluxNaveenEn,
        /// <summary>
        ///
        /// </summary>
        FluxNeringaLt,
        /// <summary>
        ///
        /// </summary>
        FluxNielsNl,
        /// <summary>
        ///
        /// </summary>
        FluxNikhilHi,
        /// <summary>
        ///
        /// </summary>
        FluxNikolaiRu,
        /// <summary>
        ///
        /// </summary>
        FluxNoelTl,
        /// <summary>
        ///
        /// </summary>
        FluxNoraEn,
        /// <summary>
        ///
        /// </summary>
        FluxNozomiJa,
        /// <summary>
        ///
        /// </summary>
        FluxOlgaRu,
        /// <summary>
        ///
        /// </summary>
        FluxOmarEn,
        /// <summary>
        ///
        /// </summary>
        FluxOskarSv,
        /// <summary>
        ///
        /// </summary>
        FluxPaigeEn,
        /// <summary>
        ///
        /// </summary>
        FluxPallaviHi,
        /// <summary>
        ///
        /// </summary>
        FluxPaolaIt,
        /// <summary>
        ///
        /// </summary>
        FluxPascalEn,
        /// <summary>
        ///
        /// </summary>
        FluxPatriciaEs,
        /// <summary>
        ///
        /// </summary>
        FluxPavanTe,
        /// <summary>
        ///
        /// </summary>
        FluxPedroPt,
        /// <summary>
        ///
        /// </summary>
        FluxPernilleDa,
        /// <summary>
        ///
        /// </summary>
        FluxPierreFr,
        /// <summary>
        ///
        /// </summary>
        FluxPilarEs,
        /// <summary>
        ///
        /// </summary>
        FluxPolinaRu,
        /// <summary>
        ///
        /// </summary>
        FluxPontusSv,
        /// <summary>
        ///
        /// </summary>
        FluxPoojaMr,
        /// <summary>
        ///
        /// </summary>
        FluxPrachiHi,
        /// <summary>
        ///
        /// </summary>
        FluxPratikMr,
        /// <summary>
        ///
        /// </summary>
        FluxPriyaEn,
        /// <summary>
        ///
        /// </summary>
        FluxRafaelEs,
        /// <summary>
        ///
        /// </summary>
        FluxRaffaeleEn,
        /// <summary>
        ///
        /// </summary>
        FluxRahulHi,
        /// <summary>
        ///
        /// </summary>
        FluxRajeshEn,
        /// <summary>
        ///
        /// </summary>
        FluxRajeshHi,
        /// <summary>
        ///
        /// </summary>
        FluxRamonEn,
        /// <summary>
        ///
        /// </summary>
        FluxRanjitEn,
        /// <summary>
        ///
        /// </summary>
        FluxRasmusDa,
        /// <summary>
        ///
        /// </summary>
        FluxRaviTe,
        /// <summary>
        ///
        /// </summary>
        FluxRayEn,
        /// <summary>
        ///
        /// </summary>
        FluxRenatoPt,
        /// <summary>
        ///
        /// </summary>
        FluxReneeEn,
        /// <summary>
        ///
        /// </summary>
        FluxRezaEn,
        /// <summary>
        ///
        /// </summary>
        FluxRicardoEn,
        /// <summary>
        ///
        /// </summary>
        FluxRicardoPt,
        /// <summary>
        ///
        /// </summary>
        FluxRikkeDa,
        /// <summary>
        ///
        /// </summary>
        FluxRinaEn,
        /// <summary>
        ///
        /// </summary>
        FluxRituHi,
        /// <summary>
        ///
        /// </summary>
        FluxRiyaEn,
        /// <summary>
        ///
        /// </summary>
        FluxRizkyId,
        /// <summary>
        ///
        /// </summary>
        FluxRobbieEn,
        /// <summary>
        ///
        /// </summary>
        FluxRobertoPt,
        /// <summary>
        ///
        /// </summary>
        FluxRobynEn,
        /// <summary>
        ///
        /// </summary>
        FluxRoccoIt,
        /// <summary>
        ///
        /// </summary>
        FluxRodrigoPt,
        /// <summary>
        ///
        /// </summary>
        FluxRohanEn,
        /// <summary>
        ///
        /// </summary>
        FluxRolfDe,
        /// <summary>
        ///
        /// </summary>
        FluxRossEn,
        /// <summary>
        ///
        /// </summary>
        FluxRoyaEn,
        /// <summary>
        ///
        /// </summary>
        FluxRubenNl,
        /// <summary>
        ///
        /// </summary>
        FluxRufusEn,
        /// <summary>
        ///
        /// </summary>
        FluxRukundoEn,
        /// <summary>
        ///
        /// </summary>
        FluxRussEn,
        /// <summary>
        ///
        /// </summary>
        FluxSabbirBn,
        /// <summary>
        ///
        /// </summary>
        FluxSaimaEn,
        /// <summary>
        ///
        /// </summary>
        FluxSandipEn,
        /// <summary>
        ///
        /// </summary>
        FluxSandyEn,
        /// <summary>
        ///
        /// </summary>
        FluxSanneNl,
        /// <summary>
        ///
        /// </summary>
        FluxSashaEn,
        /// <summary>
        ///
        /// </summary>
        FluxSayakaJa,
        /// <summary>
        ///
        /// </summary>
        FluxSeanEn,
        /// <summary>
        ///
        /// </summary>
        FluxSelmaEn,
        /// <summary>
        ///
        /// </summary>
        FluxSergeiEn,
        /// <summary>
        ///
        /// </summary>
        FluxSerkanTr,
        /// <summary>
        ///
        /// </summary>
        FluxSharonEn,
        /// <summary>
        ///
        /// </summary>
        FluxShreyaHi,
        /// <summary>
        ///
        /// </summary>
        FluxShufenZh,
        /// <summary>
        ///
        /// </summary>
        FluxShuvoBn,
        /// <summary>
        ///
        /// </summary>
        FluxSiennaEn,
        /// <summary>
        ///
        /// </summary>
        FluxSigneNo,
        /// <summary>
        ///
        /// </summary>
        FluxSiljeNo,
        /// <summary>
        ///
        /// </summary>
        FluxSiyaEn,
        /// <summary>
        ///
        /// </summary>
        FluxSmritiEn,
        /// <summary>
        ///
        /// </summary>
        FluxSnehaMr,
        /// <summary>
        ///
        /// </summary>
        FluxSofiaIt,
        /// <summary>
        ///
        /// </summary>
        FluxSolomiyaUk,
        /// <summary>
        ///
        /// </summary>
        FluxSonjaDe,
        /// <summary>
        ///
        /// </summary>
        FluxSoojinKo,
        /// <summary>
        ///
        /// </summary>
        FluxSoraEn,
        /// <summary>
        ///
        /// </summary>
        FluxSowmyaTa,
        /// <summary>
        ///
        /// </summary>
        FluxSravaniTe,
        /// <summary>
        ///
        /// </summary>
        FluxStefanoIt,
        /// <summary>
        ///
        /// </summary>
        FluxStephEn,
        /// <summary>
        ///
        /// </summary>
        FluxSteveEn,
        /// <summary>
        ///
        /// </summary>
        FluxSumaiyaBn,
        /// <summary>
        ///
        /// </summary>
        FluxSungminKo,
        /// <summary>
        ///
        /// </summary>
        FluxSunitaHi,
        /// <summary>
        ///
        /// </summary>
        FluxSvenDe,
        /// <summary>
        ///
        /// </summary>
        FluxTamaraEn,
        /// <summary>
        ///
        /// </summary>
        FluxTannerEn,
        /// <summary>
        ///
        /// </summary>
        FluxTaraEn,
        /// <summary>
        ///
        /// </summary>
        FluxTeemuFi,
        /// <summary>
        ///
        /// </summary>
        FluxTeganEn,
        /// <summary>
        ///
        /// </summary>
        FluxTeguhId,
        /// <summary>
        ///
        /// </summary>
        FluxTeklaEn,
        /// <summary>
        ///
        /// </summary>
        FluxThandiEn,
        /// <summary>
        ///
        /// </summary>
        FluxThierryFr,
        /// <summary>
        ///
        /// </summary>
        FluxTiagoEn,
        /// <summary>
        ///
        /// </summary>
        FluxTiborHu,
        /// <summary>
        ///
        /// </summary>
        FluxTobiEn,
        /// <summary>
        ///
        /// </summary>
        FluxTobiasDe,
        /// <summary>
        ///
        /// </summary>
        FluxTomasEs,
        /// <summary>
        ///
        /// </summary>
        FluxTriinEt,
        /// <summary>
        ///
        /// </summary>
        FluxTrishaTl,
        /// <summary>
        ///
        /// </summary>
        FluxUsmanUr,
        /// <summary>
        ///
        /// </summary>
        FluxValentinaEs,
        /// <summary>
        ///
        /// </summary>
        FluxVanessaEn,
        /// <summary>
        ///
        /// </summary>
        FluxVedranHr,
        /// <summary>
        ///
        /// </summary>
        FluxVeerleNl,
        /// <summary>
        ///
        /// </summary>
        FluxVegardNo,
        /// <summary>
        ///
        /// </summary>
        FluxVerenaDe,
        /// <summary>
        ///
        /// </summary>
        FluxVeroniqueFr,
        /// <summary>
        ///
        /// </summary>
        FluxVikramHi,
        /// <summary>
        ///
        /// </summary>
        FluxVincenzoIt,
        /// <summary>
        ///
        /// </summary>
        FluxVinothTa,
        /// <summary>
        ///
        /// </summary>
        FluxVitoIt,
        /// <summary>
        ///
        /// </summary>
        FluxVladimirRu,
        /// <summary>
        ///
        /// </summary>
        FluxWadeEn,
        /// <summary>
        ///
        /// </summary>
        FluxWarrenEn,
        /// <summary>
        ///
        /// </summary>
        FluxWenboZh,
        /// <summary>
        ///
        /// </summary>
        FluxWenjingZh,
        /// <summary>
        ///
        /// </summary>
        FluxWernerEn,
        /// <summary>
        ///
        /// </summary>
        FluxWesEn,
        /// <summary>
        ///
        /// </summary>
        FluxWilmaSv,
        /// <summary>
        ///
        /// </summary>
        FluxYannickDe,
        /// <summary>
        ///
        /// </summary>
        FluxYaredEn,
        /// <summary>
        ///
        /// </summary>
        FluxYasmineFr,
        /// <summary>
        ///
        /// </summary>
        FluxYawenZh,
        /// <summary>
        ///
        /// </summary>
        FluxYsabelEs,
        /// <summary>
        ///
        /// </summary>
        FluxYueEn,
        /// <summary>
        ///
        /// </summary>
        FluxYutingZh,
        /// <summary>
        ///
        /// </summary>
        FluxYvonneNl,
        /// <summary>
        ///
        /// </summary>
        FluxZeynepEn,
        /// <summary>
        ///
        /// </summary>
        FluxZeynepTr,
        /// <summary>
        ///
        /// </summary>
        FluxZhenZh,
        /// <summary>
        ///
        /// </summary>
        FluxZoeEn,
        /// <summary>
        ///
        /// </summary>
        FluxZoranEn,
        /// <summary>
        ///
        /// </summary>
        FluxZuzannaPl,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DeepgramSpeakProviderModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeepgramSpeakProviderModel value)
        {
            return value switch
            {
                DeepgramSpeakProviderModel.Aura2AlvaroEs => "aura-2-alvaro-es",
                DeepgramSpeakProviderModel.Aura2AmaltheaEn => "aura-2-amalthea-en",
                DeepgramSpeakProviderModel.Aura2AndromedaEn => "aura-2-andromeda-en",
                DeepgramSpeakProviderModel.Aura2ApolloEn => "aura-2-apollo-en",
                DeepgramSpeakProviderModel.Aura2AquilaEs => "aura-2-aquila-es",
                DeepgramSpeakProviderModel.Aura2ArcasEn => "aura-2-arcas-en",
                DeepgramSpeakProviderModel.Aura2AriesEn => "aura-2-aries-en",
                DeepgramSpeakProviderModel.Aura2AsteriaEn => "aura-2-asteria-en",
                DeepgramSpeakProviderModel.Aura2AthenaEn => "aura-2-athena-en",
                DeepgramSpeakProviderModel.Aura2AtlasEn => "aura-2-atlas-en",
                DeepgramSpeakProviderModel.Aura2AuroraEn => "aura-2-aurora-en",
                DeepgramSpeakProviderModel.Aura2CallistaEn => "aura-2-callista-en",
                DeepgramSpeakProviderModel.Aura2CarinaEs => "aura-2-carina-es",
                DeepgramSpeakProviderModel.Aura2CelesteEs => "aura-2-celeste-es",
                DeepgramSpeakProviderModel.Aura2CoraEn => "aura-2-cora-en",
                DeepgramSpeakProviderModel.Aura2CordeliaEn => "aura-2-cordelia-en",
                DeepgramSpeakProviderModel.Aura2DeliaEn => "aura-2-delia-en",
                DeepgramSpeakProviderModel.Aura2DianaEs => "aura-2-diana-es",
                DeepgramSpeakProviderModel.Aura2DracoEn => "aura-2-draco-en",
                DeepgramSpeakProviderModel.Aura2ElectraEn => "aura-2-electra-en",
                DeepgramSpeakProviderModel.Aura2EstrellaEs => "aura-2-estrella-es",
                DeepgramSpeakProviderModel.Aura2HarmoniaEn => "aura-2-harmonia-en",
                DeepgramSpeakProviderModel.Aura2HelenaEn => "aura-2-helena-en",
                DeepgramSpeakProviderModel.Aura2HeraEn => "aura-2-hera-en",
                DeepgramSpeakProviderModel.Aura2HermesEn => "aura-2-hermes-en",
                DeepgramSpeakProviderModel.Aura2HyperionEn => "aura-2-hyperion-en",
                DeepgramSpeakProviderModel.Aura2IrisEn => "aura-2-iris-en",
                DeepgramSpeakProviderModel.Aura2JanusEn => "aura-2-janus-en",
                DeepgramSpeakProviderModel.Aura2JavierEs => "aura-2-javier-es",
                DeepgramSpeakProviderModel.Aura2JunoEn => "aura-2-juno-en",
                DeepgramSpeakProviderModel.Aura2JupiterEn => "aura-2-jupiter-en",
                DeepgramSpeakProviderModel.Aura2LunaEn => "aura-2-luna-en",
                DeepgramSpeakProviderModel.Aura2MarsEn => "aura-2-mars-en",
                DeepgramSpeakProviderModel.Aura2MinervaEn => "aura-2-minerva-en",
                DeepgramSpeakProviderModel.Aura2NeptuneEn => "aura-2-neptune-en",
                DeepgramSpeakProviderModel.Aura2NestorEs => "aura-2-nestor-es",
                DeepgramSpeakProviderModel.Aura2OdysseusEn => "aura-2-odysseus-en",
                DeepgramSpeakProviderModel.Aura2OpheliaEn => "aura-2-ophelia-en",
                DeepgramSpeakProviderModel.Aura2OrionEn => "aura-2-orion-en",
                DeepgramSpeakProviderModel.Aura2OrpheusEn => "aura-2-orpheus-en",
                DeepgramSpeakProviderModel.Aura2PandoraEn => "aura-2-pandora-en",
                DeepgramSpeakProviderModel.Aura2PhoebeEn => "aura-2-phoebe-en",
                DeepgramSpeakProviderModel.Aura2PlutoEn => "aura-2-pluto-en",
                DeepgramSpeakProviderModel.Aura2SaturnEn => "aura-2-saturn-en",
                DeepgramSpeakProviderModel.Aura2SelenaEs => "aura-2-selena-es",
                DeepgramSpeakProviderModel.Aura2SeleneEn => "aura-2-selene-en",
                DeepgramSpeakProviderModel.Aura2SirioEs => "aura-2-sirio-es",
                DeepgramSpeakProviderModel.Aura2ThaliaEn => "aura-2-thalia-en",
                DeepgramSpeakProviderModel.Aura2TheiaEn => "aura-2-theia-en",
                DeepgramSpeakProviderModel.Aura2VestaEn => "aura-2-vesta-en",
                DeepgramSpeakProviderModel.Aura2ZeusEn => "aura-2-zeus-en",
                DeepgramSpeakProviderModel.AuraAngusEn => "aura-angus-en",
                DeepgramSpeakProviderModel.AuraArcasEn => "aura-arcas-en",
                DeepgramSpeakProviderModel.AuraAsteriaEn => "aura-asteria-en",
                DeepgramSpeakProviderModel.AuraAthenaEn => "aura-athena-en",
                DeepgramSpeakProviderModel.AuraHeliosEn => "aura-helios-en",
                DeepgramSpeakProviderModel.AuraHeraEn => "aura-hera-en",
                DeepgramSpeakProviderModel.AuraLunaEn => "aura-luna-en",
                DeepgramSpeakProviderModel.AuraOrionEn => "aura-orion-en",
                DeepgramSpeakProviderModel.AuraOrpheusEn => "aura-orpheus-en",
                DeepgramSpeakProviderModel.AuraPerseusEn => "aura-perseus-en",
                DeepgramSpeakProviderModel.AuraStellaEn => "aura-stella-en",
                DeepgramSpeakProviderModel.AuraZeusEn => "aura-zeus-en",
                DeepgramSpeakProviderModel.FluxAfsanaBn => "flux-afsana-bn",
                DeepgramSpeakProviderModel.FluxAgneseLv => "flux-agnese-lv",
                DeepgramSpeakProviderModel.FluxAinaEs => "flux-aina-es",
                DeepgramSpeakProviderModel.FluxAishaEn => "flux-aisha-en",
                DeepgramSpeakProviderModel.FluxAjayHi => "flux-ajay-hi",
                DeepgramSpeakProviderModel.FluxAlexisEn => "flux-alexis-en",
                DeepgramSpeakProviderModel.FluxAlfredoEs => "flux-alfredo-es",
                DeepgramSpeakProviderModel.FluxAliciaEn => "flux-alicia-en",
                DeepgramSpeakProviderModel.FluxAlmaEn => "flux-alma-en",
                DeepgramSpeakProviderModel.FluxAmaEn => "flux-ama-en",
                DeepgramSpeakProviderModel.FluxAmbreenUr => "flux-ambreen-ur",
                DeepgramSpeakProviderModel.FluxAndreiRu => "flux-andrei-ru",
                DeepgramSpeakProviderModel.FluxAngelaIt => "flux-angela-it",
                DeepgramSpeakProviderModel.FluxAnjaliHi => "flux-anjali-hi",
                DeepgramSpeakProviderModel.FluxAnoukNl => "flux-anouk-nl",
                DeepgramSpeakProviderModel.FluxArjunHi => "flux-arjun-hi",
                DeepgramSpeakProviderModel.FluxArnaudFr => "flux-arnaud-fr",
                DeepgramSpeakProviderModel.FluxArturPt => "flux-artur-pt",
                DeepgramSpeakProviderModel.FluxAruzhanEn => "flux-aruzhan-en",
                DeepgramSpeakProviderModel.FluxAxelSv => "flux-axel-sv",
                DeepgramSpeakProviderModel.FluxAyanaEn => "flux-ayana-en",
                DeepgramSpeakProviderModel.FluxAyumiJa => "flux-ayumi-ja",
                DeepgramSpeakProviderModel.FluxBartoszPl => "flux-bartosz-pl",
                DeepgramSpeakProviderModel.FluxBenceHu => "flux-bence-hu",
                DeepgramSpeakProviderModel.FluxBeneditaPt => "flux-benedita-pt",
                DeepgramSpeakProviderModel.FluxBenjaminDe => "flux-benjamin-de",
                DeepgramSpeakProviderModel.FluxBenoitFr => "flux-benoit-fr",
                DeepgramSpeakProviderModel.FluxBhavnaGu => "flux-bhavna-gu",
                DeepgramSpeakProviderModel.FluxBiancaPt => "flux-bianca-pt",
                DeepgramSpeakProviderModel.FluxBoZh => "flux-bo-zh",
                DeepgramSpeakProviderModel.FluxBramNl => "flux-bram-nl",
                DeepgramSpeakProviderModel.FluxBreeEn => "flux-bree-en",
                DeepgramSpeakProviderModel.FluxBrigitteFr => "flux-brigitte-fr",
                DeepgramSpeakProviderModel.FluxBrittanyEn => "flux-brittany-en",
                DeepgramSpeakProviderModel.FluxBrookeEn => "flux-brooke-en",
                DeepgramSpeakProviderModel.FluxBruceEn => "flux-bruce-en",
                DeepgramSpeakProviderModel.FluxBrunoPt => "flux-bruno-pt",
                DeepgramSpeakProviderModel.FluxBukolaEn => "flux-bukola-en",
                DeepgramSpeakProviderModel.FluxCamilleFr => "flux-camille-fr",
                DeepgramSpeakProviderModel.FluxCarmenEs => "flux-carmen-es",
                DeepgramSpeakProviderModel.FluxCatarinaPt => "flux-catarina-pt",
                DeepgramSpeakProviderModel.FluxCeciliaEs => "flux-cecilia-es",
                DeepgramSpeakProviderModel.FluxCharlottaSv => "flux-charlotta-sv",
                DeepgramSpeakProviderModel.FluxChiaraIt => "flux-chiara-it",
                DeepgramSpeakProviderModel.FluxChiayingZh => "flux-chiaying-zh",
                DeepgramSpeakProviderModel.FluxChloeFr => "flux-chloe-fr",
                DeepgramSpeakProviderModel.FluxChristianDe => "flux-christian-de",
                DeepgramSpeakProviderModel.FluxCiaraEn => "flux-ciara-en",
                DeepgramSpeakProviderModel.FluxClaireEn => "flux-claire-en",
                DeepgramSpeakProviderModel.FluxClarkEn => "flux-clark-en",
                DeepgramSpeakProviderModel.FluxClaudiaPt => "flux-claudia-pt",
                DeepgramSpeakProviderModel.FluxCliffEn => "flux-cliff-en",
                DeepgramSpeakProviderModel.FluxColeEn => "flux-cole-en",
                DeepgramSpeakProviderModel.FluxColinEn => "flux-colin-en",
                DeepgramSpeakProviderModel.FluxConorEn => "flux-conor-en",
                DeepgramSpeakProviderModel.FluxCosminRo => "flux-cosmin-ro",
                DeepgramSpeakProviderModel.FluxDaliborHr => "flux-dalibor-hr",
                DeepgramSpeakProviderModel.FluxDanijelaHr => "flux-danijela-hr",
                DeepgramSpeakProviderModel.FluxDawitEn => "flux-dawit-en",
                DeepgramSpeakProviderModel.FluxDeclanEn => "flux-declan-en",
                DeepgramSpeakProviderModel.FluxDeepaEn => "flux-deepa-en",
                DeepgramSpeakProviderModel.FluxDeepakEn => "flux-deepak-en",
                DeepgramSpeakProviderModel.FluxDeniseEn => "flux-denise-en",
                DeepgramSpeakProviderModel.FluxDennisEn => "flux-dennis-en",
                DeepgramSpeakProviderModel.FluxDenysUk => "flux-denys-uk",
                DeepgramSpeakProviderModel.FluxDesislavaBg => "flux-desislava-bg",
                DeepgramSpeakProviderModel.FluxDevonEn => "flux-devon-en",
                DeepgramSpeakProviderModel.FluxDewiId => "flux-dewi-id",
                DeepgramSpeakProviderModel.FluxDianeEn => "flux-diane-en",
                DeepgramSpeakProviderModel.FluxDilekTr => "flux-dilek-tr",
                DeepgramSpeakProviderModel.FluxDirkNl => "flux-dirk-nl",
                DeepgramSpeakProviderModel.FluxDivyaHi => "flux-divya-hi",
                DeepgramSpeakProviderModel.FluxDomagojHr => "flux-domagoj-hr",
                DeepgramSpeakProviderModel.FluxDominikaSk => "flux-dominika-sk",
                DeepgramSpeakProviderModel.FluxDonovanEn => "flux-donovan-en",
                DeepgramSpeakProviderModel.FluxDouglasEn => "flux-douglas-en",
                DeepgramSpeakProviderModel.FluxDrewEn => "flux-drew-en",
                DeepgramSpeakProviderModel.FluxDritaEn => "flux-drita-en",
                DeepgramSpeakProviderModel.FluxDuvanEs => "flux-duvan-es",
                DeepgramSpeakProviderModel.FluxEcemTr => "flux-ecem-tr",
                DeepgramSpeakProviderModel.FluxEdgarsLv => "flux-edgars-lv",
                DeepgramSpeakProviderModel.FluxEduardoEs => "flux-eduardo-es",
                DeepgramSpeakProviderModel.FluxElijahEn => "flux-elijah-en",
                DeepgramSpeakProviderModel.FluxEliseEn => "flux-elise-en",
                DeepgramSpeakProviderModel.FluxElmarieEn => "flux-elmarie-en",
                DeepgramSpeakProviderModel.FluxEmreTr => "flux-emre-tr",
                DeepgramSpeakProviderModel.FluxErlendNo => "flux-erlend-no",
                DeepgramSpeakProviderModel.FluxErnestoEs => "flux-ernesto-es",
                DeepgramSpeakProviderModel.FluxEspenNo => "flux-espen-no",
                DeepgramSpeakProviderModel.FluxEszterHu => "flux-eszter-hu",
                DeepgramSpeakProviderModel.FluxEunjiKo => "flux-eunji-ko",
                DeepgramSpeakProviderModel.FluxEwaPl => "flux-ewa-pl",
                DeepgramSpeakProviderModel.FluxFajarId => "flux-fajar-id",
                DeepgramSpeakProviderModel.FluxFarahEn => "flux-farah-en",
                DeepgramSpeakProviderModel.FluxFedericoIt => "flux-federico-it",
                DeepgramSpeakProviderModel.FluxFernandaEs => "flux-fernanda-es",
                DeepgramSpeakProviderModel.FluxFiorellaEs => "flux-fiorella-es",
                DeepgramSpeakProviderModel.FluxFitriId => "flux-fitri-id",
                DeepgramSpeakProviderModel.FluxFleurNl => "flux-fleur-nl",
                DeepgramSpeakProviderModel.FluxFlorenceEn => "flux-florence-en",
                DeepgramSpeakProviderModel.FluxFlorianFr => "flux-florian-fr",
                DeepgramSpeakProviderModel.FluxFridaSv => "flux-frida-sv",
                DeepgramSpeakProviderModel.FluxGemmaEn => "flux-gemma-en",
                DeepgramSpeakProviderModel.FluxGerganaBg => "flux-gergana-bg",
                DeepgramSpeakProviderModel.FluxGinaEn => "flux-gina-en",
                DeepgramSpeakProviderModel.FluxGiorgioEn => "flux-giorgio-en",
                DeepgramSpeakProviderModel.FluxGiorgioIt => "flux-giorgio-it",
                DeepgramSpeakProviderModel.FluxGizemTr => "flux-gizem-tr",
                DeepgramSpeakProviderModel.FluxGodaLt => "flux-goda-lt",
                DeepgramSpeakProviderModel.FluxGokulTa => "flux-gokul-ta",
                DeepgramSpeakProviderModel.FluxGregorSl => "flux-gregor-sl",
                DeepgramSpeakProviderModel.FluxGunelEn => "flux-gunel-en",
                DeepgramSpeakProviderModel.FluxGustavoEs => "flux-gustavo-es",
                DeepgramSpeakProviderModel.FluxHalEn => "flux-hal-en",
                DeepgramSpeakProviderModel.FluxHaleyEn => "flux-haley-en",
                DeepgramSpeakProviderModel.FluxHannahEn => "flux-hannah-en",
                DeepgramSpeakProviderModel.FluxHaoEn => "flux-hao-en",
                DeepgramSpeakProviderModel.FluxHaoranZh => "flux-haoran-zh",
                DeepgramSpeakProviderModel.FluxHarpreetEn => "flux-harpreet-en",
                DeepgramSpeakProviderModel.FluxHarrietEn => "flux-harriet-en",
                DeepgramSpeakProviderModel.FluxHayatoJa => "flux-hayato-ja",
                DeepgramSpeakProviderModel.FluxHaziqMs => "flux-haziq-ms",
                DeepgramSpeakProviderModel.FluxHeatherEn => "flux-heather-en",
                DeepgramSpeakProviderModel.FluxHendrikEn => "flux-hendrik-en",
                DeepgramSpeakProviderModel.FluxHetalGu => "flux-hetal-gu",
                DeepgramSpeakProviderModel.FluxHoaEn => "flux-hoa-en",
                DeepgramSpeakProviderModel.FluxHoaVi => "flux-hoa-vi",
                DeepgramSpeakProviderModel.FluxHollyEn => "flux-holly-en",
                DeepgramSpeakProviderModel.FluxHugoPt => "flux-hugo-pt",
                DeepgramSpeakProviderModel.FluxHyunwooKo => "flux-hyunwoo-ko",
                DeepgramSpeakProviderModel.FluxIdaNo => "flux-ida-no",
                DeepgramSpeakProviderModel.FluxIngridEn => "flux-ingrid-en",
                DeepgramSpeakProviderModel.FluxIoanaRo => "flux-ioana-ro",
                DeepgramSpeakProviderModel.FluxIreneNl => "flux-irene-nl",
                DeepgramSpeakProviderModel.FluxIshratBn => "flux-ishrat-bn",
                DeepgramSpeakProviderModel.FluxIzzahMs => "flux-izzah-ms",
                DeepgramSpeakProviderModel.FluxJackEn => "flux-jack-en",
                DeepgramSpeakProviderModel.FluxJaimeEs => "flux-jaime-es",
                DeepgramSpeakProviderModel.FluxJakubCs => "flux-jakub-cs",
                DeepgramSpeakProviderModel.FluxJamilaEn => "flux-jamila-en",
                DeepgramSpeakProviderModel.FluxJanineDe => "flux-janine-de",
                DeepgramSpeakProviderModel.FluxJasnaHr => "flux-jasna-hr",
                DeepgramSpeakProviderModel.FluxJeromeTl => "flux-jerome-tl",
                DeepgramSpeakProviderModel.FluxJessEn => "flux-jess-en",
                DeepgramSpeakProviderModel.FluxJianZh => "flux-jian-zh",
                DeepgramSpeakProviderModel.FluxJiayiEn => "flux-jiayi-en",
                DeepgramSpeakProviderModel.FluxJieZh => "flux-jie-zh",
                DeepgramSpeakProviderModel.FluxJigneshGu => "flux-jignesh-gu",
                DeepgramSpeakProviderModel.FluxJomarTl => "flux-jomar-tl",
                DeepgramSpeakProviderModel.FluxJordanEn => "flux-jordan-en",
                DeepgramSpeakProviderModel.FluxJordiCa => "flux-jordi-ca",
                DeepgramSpeakProviderModel.FluxJosipaHr => "flux-josipa-hr",
                DeepgramSpeakProviderModel.FluxJuditCa => "flux-judit-ca",
                DeepgramSpeakProviderModel.FluxJulienFr => "flux-julien-fr",
                DeepgramSpeakProviderModel.FluxJurajSk => "flux-juraj-sk",
                DeepgramSpeakProviderModel.FluxJustynaPl => "flux-justyna-pl",
                DeepgramSpeakProviderModel.FluxJyotiHi => "flux-jyoti-hi",
                DeepgramSpeakProviderModel.FluxKacperPl => "flux-kacper-pl",
                DeepgramSpeakProviderModel.FluxKaiEn => "flux-kai-en",
                DeepgramSpeakProviderModel.FluxKamranEn => "flux-kamran-en",
                DeepgramSpeakProviderModel.FluxKarimEn => "flux-karim-en",
                DeepgramSpeakProviderModel.FluxKatjaSl => "flux-katja-sl",
                DeepgramSpeakProviderModel.FluxKatyaEn => "flux-katya-en",
                DeepgramSpeakProviderModel.FluxKavyaTa => "flux-kavya-ta",
                DeepgramSpeakProviderModel.FluxKelseyEn => "flux-kelsey-en",
                DeepgramSpeakProviderModel.FluxKingaHu => "flux-kinga-hu",
                DeepgramSpeakProviderModel.FluxKirillRu => "flux-kirill-ru",
                DeepgramSpeakProviderModel.FluxKirsiFi => "flux-kirsi-fi",
                DeepgramSpeakProviderModel.FluxKitEn => "flux-kit-en",
                DeepgramSpeakProviderModel.FluxKlaraEn => "flux-klara-en",
                DeepgramSpeakProviderModel.FluxKofiEn => "flux-kofi-en",
                DeepgramSpeakProviderModel.FluxKonradPl => "flux-konrad-pl",
                DeepgramSpeakProviderModel.FluxKostasEl => "flux-kostas-el",
                DeepgramSpeakProviderModel.FluxKristaEn => "flux-krista-en",
                DeepgramSpeakProviderModel.FluxKuanyuZh => "flux-kuanyu-zh",
                DeepgramSpeakProviderModel.FluxLeandroPt => "flux-leandro-pt",
                DeepgramSpeakProviderModel.FluxLeonEn => "flux-leon-en",
                DeepgramSpeakProviderModel.FluxLeonieDe => "flux-leonie-de",
                DeepgramSpeakProviderModel.FluxLevanEn => "flux-levan-en",
                DeepgramSpeakProviderModel.FluxLiezelTl => "flux-liezel-tl",
                DeepgramSpeakProviderModel.FluxLijuanZh => "flux-lijuan-zh",
                DeepgramSpeakProviderModel.FluxLorenaEn => "flux-lorena-en",
                DeepgramSpeakProviderModel.FluxLotteNl => "flux-lotte-nl",
                DeepgramSpeakProviderModel.FluxLucieEn => "flux-lucie-en",
                DeepgramSpeakProviderModel.FluxLudvigSv => "flux-ludvig-sv",
                DeepgramSpeakProviderModel.FluxLukeEn => "flux-luke-en",
                DeepgramSpeakProviderModel.FluxLuukNl => "flux-luuk-nl",
                DeepgramSpeakProviderModel.FluxMadhuraEn => "flux-madhura-en",
                DeepgramSpeakProviderModel.FluxMaeveEn => "flux-maeve-en",
                DeepgramSpeakProviderModel.FluxMagdalenaDe => "flux-magdalena-de",
                DeepgramSpeakProviderModel.FluxMalalaiEn => "flux-malalai-en",
                DeepgramSpeakProviderModel.FluxMamunBn => "flux-mamun-bn",
                DeepgramSpeakProviderModel.FluxManjunathKn => "flux-manjunath-kn",
                DeepgramSpeakProviderModel.FluxManlokZh => "flux-manlok-zh",
                DeepgramSpeakProviderModel.FluxManziEn => "flux-manzi-en",
                DeepgramSpeakProviderModel.FluxMarceloEn => "flux-marcelo-en",
                DeepgramSpeakProviderModel.FluxMarciaPt => "flux-marcia-pt",
                DeepgramSpeakProviderModel.FluxMarcusEn => "flux-marcus-en",
                DeepgramSpeakProviderModel.FluxMargaretEn => "flux-margaret-en",
                DeepgramSpeakProviderModel.FluxMarianaPt => "flux-mariana-pt",
                DeepgramSpeakProviderModel.FluxMartaPt => "flux-marta-pt",
                DeepgramSpeakProviderModel.FluxMartinEs => "flux-martin-es",
                DeepgramSpeakProviderModel.FluxMateusPt => "flux-mateus-pt",
                DeepgramSpeakProviderModel.FluxMathieuFr => "flux-mathieu-fr",
                DeepgramSpeakProviderModel.FluxMatteoIt => "flux-matteo-it",
                DeepgramSpeakProviderModel.FluxMauricioEs => "flux-mauricio-es",
                DeepgramSpeakProviderModel.FluxMaximRu => "flux-maxim-ru",
                DeepgramSpeakProviderModel.FluxMayaEn => "flux-maya-en",
                DeepgramSpeakProviderModel.FluxMbaliEn => "flux-mbali-en",
                DeepgramSpeakProviderModel.FluxMeenaEn => "flux-meena-en",
                DeepgramSpeakProviderModel.FluxMeghanEn => "flux-meghan-en",
                DeepgramSpeakProviderModel.FluxMehmetTr => "flux-mehmet-tr",
                DeepgramSpeakProviderModel.FluxMiguelPt => "flux-miguel-pt",
                DeepgramSpeakProviderModel.FluxMihaelaHr => "flux-mihaela-hr",
                DeepgramSpeakProviderModel.FluxMikelEn => "flux-mikel-en",
                DeepgramSpeakProviderModel.FluxMikhailRu => "flux-mikhail-ru",
                DeepgramSpeakProviderModel.FluxMikyungKo => "flux-mikyung-ko",
                DeepgramSpeakProviderModel.FluxMilesEn => "flux-miles-en",
                DeepgramSpeakProviderModel.FluxMinhVi => "flux-minh-vi",
                DeepgramSpeakProviderModel.FluxMinjunKo => "flux-minjun-ko",
                DeepgramSpeakProviderModel.FluxModouEn => "flux-modou-en",
                DeepgramSpeakProviderModel.FluxMoniqueNl => "flux-monique-nl",
                DeepgramSpeakProviderModel.FluxMoritzDe => "flux-moritz-de",
                DeepgramSpeakProviderModel.FluxNadineDe => "flux-nadine-de",
                DeepgramSpeakProviderModel.FluxNandiniEn => "flux-nandini-en",
                DeepgramSpeakProviderModel.FluxNasreenEn => "flux-nasreen-en",
                DeepgramSpeakProviderModel.FluxNataliaRu => "flux-natalia-ru",
                DeepgramSpeakProviderModel.FluxNaveenEn => "flux-naveen-en",
                DeepgramSpeakProviderModel.FluxNeringaLt => "flux-neringa-lt",
                DeepgramSpeakProviderModel.FluxNielsNl => "flux-niels-nl",
                DeepgramSpeakProviderModel.FluxNikhilHi => "flux-nikhil-hi",
                DeepgramSpeakProviderModel.FluxNikolaiRu => "flux-nikolai-ru",
                DeepgramSpeakProviderModel.FluxNoelTl => "flux-noel-tl",
                DeepgramSpeakProviderModel.FluxNoraEn => "flux-nora-en",
                DeepgramSpeakProviderModel.FluxNozomiJa => "flux-nozomi-ja",
                DeepgramSpeakProviderModel.FluxOlgaRu => "flux-olga-ru",
                DeepgramSpeakProviderModel.FluxOmarEn => "flux-omar-en",
                DeepgramSpeakProviderModel.FluxOskarSv => "flux-oskar-sv",
                DeepgramSpeakProviderModel.FluxPaigeEn => "flux-paige-en",
                DeepgramSpeakProviderModel.FluxPallaviHi => "flux-pallavi-hi",
                DeepgramSpeakProviderModel.FluxPaolaIt => "flux-paola-it",
                DeepgramSpeakProviderModel.FluxPascalEn => "flux-pascal-en",
                DeepgramSpeakProviderModel.FluxPatriciaEs => "flux-patricia-es",
                DeepgramSpeakProviderModel.FluxPavanTe => "flux-pavan-te",
                DeepgramSpeakProviderModel.FluxPedroPt => "flux-pedro-pt",
                DeepgramSpeakProviderModel.FluxPernilleDa => "flux-pernille-da",
                DeepgramSpeakProviderModel.FluxPierreFr => "flux-pierre-fr",
                DeepgramSpeakProviderModel.FluxPilarEs => "flux-pilar-es",
                DeepgramSpeakProviderModel.FluxPolinaRu => "flux-polina-ru",
                DeepgramSpeakProviderModel.FluxPontusSv => "flux-pontus-sv",
                DeepgramSpeakProviderModel.FluxPoojaMr => "flux-pooja-mr",
                DeepgramSpeakProviderModel.FluxPrachiHi => "flux-prachi-hi",
                DeepgramSpeakProviderModel.FluxPratikMr => "flux-pratik-mr",
                DeepgramSpeakProviderModel.FluxPriyaEn => "flux-priya-en",
                DeepgramSpeakProviderModel.FluxRafaelEs => "flux-rafael-es",
                DeepgramSpeakProviderModel.FluxRaffaeleEn => "flux-raffaele-en",
                DeepgramSpeakProviderModel.FluxRahulHi => "flux-rahul-hi",
                DeepgramSpeakProviderModel.FluxRajeshEn => "flux-rajesh-en",
                DeepgramSpeakProviderModel.FluxRajeshHi => "flux-rajesh-hi",
                DeepgramSpeakProviderModel.FluxRamonEn => "flux-ramon-en",
                DeepgramSpeakProviderModel.FluxRanjitEn => "flux-ranjit-en",
                DeepgramSpeakProviderModel.FluxRasmusDa => "flux-rasmus-da",
                DeepgramSpeakProviderModel.FluxRaviTe => "flux-ravi-te",
                DeepgramSpeakProviderModel.FluxRayEn => "flux-ray-en",
                DeepgramSpeakProviderModel.FluxRenatoPt => "flux-renato-pt",
                DeepgramSpeakProviderModel.FluxReneeEn => "flux-renee-en",
                DeepgramSpeakProviderModel.FluxRezaEn => "flux-reza-en",
                DeepgramSpeakProviderModel.FluxRicardoEn => "flux-ricardo-en",
                DeepgramSpeakProviderModel.FluxRicardoPt => "flux-ricardo-pt",
                DeepgramSpeakProviderModel.FluxRikkeDa => "flux-rikke-da",
                DeepgramSpeakProviderModel.FluxRinaEn => "flux-rina-en",
                DeepgramSpeakProviderModel.FluxRituHi => "flux-ritu-hi",
                DeepgramSpeakProviderModel.FluxRiyaEn => "flux-riya-en",
                DeepgramSpeakProviderModel.FluxRizkyId => "flux-rizky-id",
                DeepgramSpeakProviderModel.FluxRobbieEn => "flux-robbie-en",
                DeepgramSpeakProviderModel.FluxRobertoPt => "flux-roberto-pt",
                DeepgramSpeakProviderModel.FluxRobynEn => "flux-robyn-en",
                DeepgramSpeakProviderModel.FluxRoccoIt => "flux-rocco-it",
                DeepgramSpeakProviderModel.FluxRodrigoPt => "flux-rodrigo-pt",
                DeepgramSpeakProviderModel.FluxRohanEn => "flux-rohan-en",
                DeepgramSpeakProviderModel.FluxRolfDe => "flux-rolf-de",
                DeepgramSpeakProviderModel.FluxRossEn => "flux-ross-en",
                DeepgramSpeakProviderModel.FluxRoyaEn => "flux-roya-en",
                DeepgramSpeakProviderModel.FluxRubenNl => "flux-ruben-nl",
                DeepgramSpeakProviderModel.FluxRufusEn => "flux-rufus-en",
                DeepgramSpeakProviderModel.FluxRukundoEn => "flux-rukundo-en",
                DeepgramSpeakProviderModel.FluxRussEn => "flux-russ-en",
                DeepgramSpeakProviderModel.FluxSabbirBn => "flux-sabbir-bn",
                DeepgramSpeakProviderModel.FluxSaimaEn => "flux-saima-en",
                DeepgramSpeakProviderModel.FluxSandipEn => "flux-sandip-en",
                DeepgramSpeakProviderModel.FluxSandyEn => "flux-sandy-en",
                DeepgramSpeakProviderModel.FluxSanneNl => "flux-sanne-nl",
                DeepgramSpeakProviderModel.FluxSashaEn => "flux-sasha-en",
                DeepgramSpeakProviderModel.FluxSayakaJa => "flux-sayaka-ja",
                DeepgramSpeakProviderModel.FluxSeanEn => "flux-sean-en",
                DeepgramSpeakProviderModel.FluxSelmaEn => "flux-selma-en",
                DeepgramSpeakProviderModel.FluxSergeiEn => "flux-sergei-en",
                DeepgramSpeakProviderModel.FluxSerkanTr => "flux-serkan-tr",
                DeepgramSpeakProviderModel.FluxSharonEn => "flux-sharon-en",
                DeepgramSpeakProviderModel.FluxShreyaHi => "flux-shreya-hi",
                DeepgramSpeakProviderModel.FluxShufenZh => "flux-shufen-zh",
                DeepgramSpeakProviderModel.FluxShuvoBn => "flux-shuvo-bn",
                DeepgramSpeakProviderModel.FluxSiennaEn => "flux-sienna-en",
                DeepgramSpeakProviderModel.FluxSigneNo => "flux-signe-no",
                DeepgramSpeakProviderModel.FluxSiljeNo => "flux-silje-no",
                DeepgramSpeakProviderModel.FluxSiyaEn => "flux-siya-en",
                DeepgramSpeakProviderModel.FluxSmritiEn => "flux-smriti-en",
                DeepgramSpeakProviderModel.FluxSnehaMr => "flux-sneha-mr",
                DeepgramSpeakProviderModel.FluxSofiaIt => "flux-sofia-it",
                DeepgramSpeakProviderModel.FluxSolomiyaUk => "flux-solomiya-uk",
                DeepgramSpeakProviderModel.FluxSonjaDe => "flux-sonja-de",
                DeepgramSpeakProviderModel.FluxSoojinKo => "flux-soojin-ko",
                DeepgramSpeakProviderModel.FluxSoraEn => "flux-sora-en",
                DeepgramSpeakProviderModel.FluxSowmyaTa => "flux-sowmya-ta",
                DeepgramSpeakProviderModel.FluxSravaniTe => "flux-sravani-te",
                DeepgramSpeakProviderModel.FluxStefanoIt => "flux-stefano-it",
                DeepgramSpeakProviderModel.FluxStephEn => "flux-steph-en",
                DeepgramSpeakProviderModel.FluxSteveEn => "flux-steve-en",
                DeepgramSpeakProviderModel.FluxSumaiyaBn => "flux-sumaiya-bn",
                DeepgramSpeakProviderModel.FluxSungminKo => "flux-sungmin-ko",
                DeepgramSpeakProviderModel.FluxSunitaHi => "flux-sunita-hi",
                DeepgramSpeakProviderModel.FluxSvenDe => "flux-sven-de",
                DeepgramSpeakProviderModel.FluxTamaraEn => "flux-tamara-en",
                DeepgramSpeakProviderModel.FluxTannerEn => "flux-tanner-en",
                DeepgramSpeakProviderModel.FluxTaraEn => "flux-tara-en",
                DeepgramSpeakProviderModel.FluxTeemuFi => "flux-teemu-fi",
                DeepgramSpeakProviderModel.FluxTeganEn => "flux-tegan-en",
                DeepgramSpeakProviderModel.FluxTeguhId => "flux-teguh-id",
                DeepgramSpeakProviderModel.FluxTeklaEn => "flux-tekla-en",
                DeepgramSpeakProviderModel.FluxThandiEn => "flux-thandi-en",
                DeepgramSpeakProviderModel.FluxThierryFr => "flux-thierry-fr",
                DeepgramSpeakProviderModel.FluxTiagoEn => "flux-tiago-en",
                DeepgramSpeakProviderModel.FluxTiborHu => "flux-tibor-hu",
                DeepgramSpeakProviderModel.FluxTobiEn => "flux-tobi-en",
                DeepgramSpeakProviderModel.FluxTobiasDe => "flux-tobias-de",
                DeepgramSpeakProviderModel.FluxTomasEs => "flux-tomas-es",
                DeepgramSpeakProviderModel.FluxTriinEt => "flux-triin-et",
                DeepgramSpeakProviderModel.FluxTrishaTl => "flux-trisha-tl",
                DeepgramSpeakProviderModel.FluxUsmanUr => "flux-usman-ur",
                DeepgramSpeakProviderModel.FluxValentinaEs => "flux-valentina-es",
                DeepgramSpeakProviderModel.FluxVanessaEn => "flux-vanessa-en",
                DeepgramSpeakProviderModel.FluxVedranHr => "flux-vedran-hr",
                DeepgramSpeakProviderModel.FluxVeerleNl => "flux-veerle-nl",
                DeepgramSpeakProviderModel.FluxVegardNo => "flux-vegard-no",
                DeepgramSpeakProviderModel.FluxVerenaDe => "flux-verena-de",
                DeepgramSpeakProviderModel.FluxVeroniqueFr => "flux-veronique-fr",
                DeepgramSpeakProviderModel.FluxVikramHi => "flux-vikram-hi",
                DeepgramSpeakProviderModel.FluxVincenzoIt => "flux-vincenzo-it",
                DeepgramSpeakProviderModel.FluxVinothTa => "flux-vinoth-ta",
                DeepgramSpeakProviderModel.FluxVitoIt => "flux-vito-it",
                DeepgramSpeakProviderModel.FluxVladimirRu => "flux-vladimir-ru",
                DeepgramSpeakProviderModel.FluxWadeEn => "flux-wade-en",
                DeepgramSpeakProviderModel.FluxWarrenEn => "flux-warren-en",
                DeepgramSpeakProviderModel.FluxWenboZh => "flux-wenbo-zh",
                DeepgramSpeakProviderModel.FluxWenjingZh => "flux-wenjing-zh",
                DeepgramSpeakProviderModel.FluxWernerEn => "flux-werner-en",
                DeepgramSpeakProviderModel.FluxWesEn => "flux-wes-en",
                DeepgramSpeakProviderModel.FluxWilmaSv => "flux-wilma-sv",
                DeepgramSpeakProviderModel.FluxYannickDe => "flux-yannick-de",
                DeepgramSpeakProviderModel.FluxYaredEn => "flux-yared-en",
                DeepgramSpeakProviderModel.FluxYasmineFr => "flux-yasmine-fr",
                DeepgramSpeakProviderModel.FluxYawenZh => "flux-yawen-zh",
                DeepgramSpeakProviderModel.FluxYsabelEs => "flux-ysabel-es",
                DeepgramSpeakProviderModel.FluxYueEn => "flux-yue-en",
                DeepgramSpeakProviderModel.FluxYutingZh => "flux-yuting-zh",
                DeepgramSpeakProviderModel.FluxYvonneNl => "flux-yvonne-nl",
                DeepgramSpeakProviderModel.FluxZeynepEn => "flux-zeynep-en",
                DeepgramSpeakProviderModel.FluxZeynepTr => "flux-zeynep-tr",
                DeepgramSpeakProviderModel.FluxZhenZh => "flux-zhen-zh",
                DeepgramSpeakProviderModel.FluxZoeEn => "flux-zoe-en",
                DeepgramSpeakProviderModel.FluxZoranEn => "flux-zoran-en",
                DeepgramSpeakProviderModel.FluxZuzannaPl => "flux-zuzanna-pl",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeepgramSpeakProviderModel? ToEnum(string value)
        {
            return value switch
            {
                "aura-2-alvaro-es" => DeepgramSpeakProviderModel.Aura2AlvaroEs,
                "aura-2-amalthea-en" => DeepgramSpeakProviderModel.Aura2AmaltheaEn,
                "aura-2-andromeda-en" => DeepgramSpeakProviderModel.Aura2AndromedaEn,
                "aura-2-apollo-en" => DeepgramSpeakProviderModel.Aura2ApolloEn,
                "aura-2-aquila-es" => DeepgramSpeakProviderModel.Aura2AquilaEs,
                "aura-2-arcas-en" => DeepgramSpeakProviderModel.Aura2ArcasEn,
                "aura-2-aries-en" => DeepgramSpeakProviderModel.Aura2AriesEn,
                "aura-2-asteria-en" => DeepgramSpeakProviderModel.Aura2AsteriaEn,
                "aura-2-athena-en" => DeepgramSpeakProviderModel.Aura2AthenaEn,
                "aura-2-atlas-en" => DeepgramSpeakProviderModel.Aura2AtlasEn,
                "aura-2-aurora-en" => DeepgramSpeakProviderModel.Aura2AuroraEn,
                "aura-2-callista-en" => DeepgramSpeakProviderModel.Aura2CallistaEn,
                "aura-2-carina-es" => DeepgramSpeakProviderModel.Aura2CarinaEs,
                "aura-2-celeste-es" => DeepgramSpeakProviderModel.Aura2CelesteEs,
                "aura-2-cora-en" => DeepgramSpeakProviderModel.Aura2CoraEn,
                "aura-2-cordelia-en" => DeepgramSpeakProviderModel.Aura2CordeliaEn,
                "aura-2-delia-en" => DeepgramSpeakProviderModel.Aura2DeliaEn,
                "aura-2-diana-es" => DeepgramSpeakProviderModel.Aura2DianaEs,
                "aura-2-draco-en" => DeepgramSpeakProviderModel.Aura2DracoEn,
                "aura-2-electra-en" => DeepgramSpeakProviderModel.Aura2ElectraEn,
                "aura-2-estrella-es" => DeepgramSpeakProviderModel.Aura2EstrellaEs,
                "aura-2-harmonia-en" => DeepgramSpeakProviderModel.Aura2HarmoniaEn,
                "aura-2-helena-en" => DeepgramSpeakProviderModel.Aura2HelenaEn,
                "aura-2-hera-en" => DeepgramSpeakProviderModel.Aura2HeraEn,
                "aura-2-hermes-en" => DeepgramSpeakProviderModel.Aura2HermesEn,
                "aura-2-hyperion-en" => DeepgramSpeakProviderModel.Aura2HyperionEn,
                "aura-2-iris-en" => DeepgramSpeakProviderModel.Aura2IrisEn,
                "aura-2-janus-en" => DeepgramSpeakProviderModel.Aura2JanusEn,
                "aura-2-javier-es" => DeepgramSpeakProviderModel.Aura2JavierEs,
                "aura-2-juno-en" => DeepgramSpeakProviderModel.Aura2JunoEn,
                "aura-2-jupiter-en" => DeepgramSpeakProviderModel.Aura2JupiterEn,
                "aura-2-luna-en" => DeepgramSpeakProviderModel.Aura2LunaEn,
                "aura-2-mars-en" => DeepgramSpeakProviderModel.Aura2MarsEn,
                "aura-2-minerva-en" => DeepgramSpeakProviderModel.Aura2MinervaEn,
                "aura-2-neptune-en" => DeepgramSpeakProviderModel.Aura2NeptuneEn,
                "aura-2-nestor-es" => DeepgramSpeakProviderModel.Aura2NestorEs,
                "aura-2-odysseus-en" => DeepgramSpeakProviderModel.Aura2OdysseusEn,
                "aura-2-ophelia-en" => DeepgramSpeakProviderModel.Aura2OpheliaEn,
                "aura-2-orion-en" => DeepgramSpeakProviderModel.Aura2OrionEn,
                "aura-2-orpheus-en" => DeepgramSpeakProviderModel.Aura2OrpheusEn,
                "aura-2-pandora-en" => DeepgramSpeakProviderModel.Aura2PandoraEn,
                "aura-2-phoebe-en" => DeepgramSpeakProviderModel.Aura2PhoebeEn,
                "aura-2-pluto-en" => DeepgramSpeakProviderModel.Aura2PlutoEn,
                "aura-2-saturn-en" => DeepgramSpeakProviderModel.Aura2SaturnEn,
                "aura-2-selena-es" => DeepgramSpeakProviderModel.Aura2SelenaEs,
                "aura-2-selene-en" => DeepgramSpeakProviderModel.Aura2SeleneEn,
                "aura-2-sirio-es" => DeepgramSpeakProviderModel.Aura2SirioEs,
                "aura-2-thalia-en" => DeepgramSpeakProviderModel.Aura2ThaliaEn,
                "aura-2-theia-en" => DeepgramSpeakProviderModel.Aura2TheiaEn,
                "aura-2-vesta-en" => DeepgramSpeakProviderModel.Aura2VestaEn,
                "aura-2-zeus-en" => DeepgramSpeakProviderModel.Aura2ZeusEn,
                "aura-angus-en" => DeepgramSpeakProviderModel.AuraAngusEn,
                "aura-arcas-en" => DeepgramSpeakProviderModel.AuraArcasEn,
                "aura-asteria-en" => DeepgramSpeakProviderModel.AuraAsteriaEn,
                "aura-athena-en" => DeepgramSpeakProviderModel.AuraAthenaEn,
                "aura-helios-en" => DeepgramSpeakProviderModel.AuraHeliosEn,
                "aura-hera-en" => DeepgramSpeakProviderModel.AuraHeraEn,
                "aura-luna-en" => DeepgramSpeakProviderModel.AuraLunaEn,
                "aura-orion-en" => DeepgramSpeakProviderModel.AuraOrionEn,
                "aura-orpheus-en" => DeepgramSpeakProviderModel.AuraOrpheusEn,
                "aura-perseus-en" => DeepgramSpeakProviderModel.AuraPerseusEn,
                "aura-stella-en" => DeepgramSpeakProviderModel.AuraStellaEn,
                "aura-zeus-en" => DeepgramSpeakProviderModel.AuraZeusEn,
                "flux-afsana-bn" => DeepgramSpeakProviderModel.FluxAfsanaBn,
                "flux-agnese-lv" => DeepgramSpeakProviderModel.FluxAgneseLv,
                "flux-aina-es" => DeepgramSpeakProviderModel.FluxAinaEs,
                "flux-aisha-en" => DeepgramSpeakProviderModel.FluxAishaEn,
                "flux-ajay-hi" => DeepgramSpeakProviderModel.FluxAjayHi,
                "flux-alexis-en" => DeepgramSpeakProviderModel.FluxAlexisEn,
                "flux-alfredo-es" => DeepgramSpeakProviderModel.FluxAlfredoEs,
                "flux-alicia-en" => DeepgramSpeakProviderModel.FluxAliciaEn,
                "flux-alma-en" => DeepgramSpeakProviderModel.FluxAlmaEn,
                "flux-ama-en" => DeepgramSpeakProviderModel.FluxAmaEn,
                "flux-ambreen-ur" => DeepgramSpeakProviderModel.FluxAmbreenUr,
                "flux-andrei-ru" => DeepgramSpeakProviderModel.FluxAndreiRu,
                "flux-angela-it" => DeepgramSpeakProviderModel.FluxAngelaIt,
                "flux-anjali-hi" => DeepgramSpeakProviderModel.FluxAnjaliHi,
                "flux-anouk-nl" => DeepgramSpeakProviderModel.FluxAnoukNl,
                "flux-arjun-hi" => DeepgramSpeakProviderModel.FluxArjunHi,
                "flux-arnaud-fr" => DeepgramSpeakProviderModel.FluxArnaudFr,
                "flux-artur-pt" => DeepgramSpeakProviderModel.FluxArturPt,
                "flux-aruzhan-en" => DeepgramSpeakProviderModel.FluxAruzhanEn,
                "flux-axel-sv" => DeepgramSpeakProviderModel.FluxAxelSv,
                "flux-ayana-en" => DeepgramSpeakProviderModel.FluxAyanaEn,
                "flux-ayumi-ja" => DeepgramSpeakProviderModel.FluxAyumiJa,
                "flux-bartosz-pl" => DeepgramSpeakProviderModel.FluxBartoszPl,
                "flux-bence-hu" => DeepgramSpeakProviderModel.FluxBenceHu,
                "flux-benedita-pt" => DeepgramSpeakProviderModel.FluxBeneditaPt,
                "flux-benjamin-de" => DeepgramSpeakProviderModel.FluxBenjaminDe,
                "flux-benoit-fr" => DeepgramSpeakProviderModel.FluxBenoitFr,
                "flux-bhavna-gu" => DeepgramSpeakProviderModel.FluxBhavnaGu,
                "flux-bianca-pt" => DeepgramSpeakProviderModel.FluxBiancaPt,
                "flux-bo-zh" => DeepgramSpeakProviderModel.FluxBoZh,
                "flux-bram-nl" => DeepgramSpeakProviderModel.FluxBramNl,
                "flux-bree-en" => DeepgramSpeakProviderModel.FluxBreeEn,
                "flux-brigitte-fr" => DeepgramSpeakProviderModel.FluxBrigitteFr,
                "flux-brittany-en" => DeepgramSpeakProviderModel.FluxBrittanyEn,
                "flux-brooke-en" => DeepgramSpeakProviderModel.FluxBrookeEn,
                "flux-bruce-en" => DeepgramSpeakProviderModel.FluxBruceEn,
                "flux-bruno-pt" => DeepgramSpeakProviderModel.FluxBrunoPt,
                "flux-bukola-en" => DeepgramSpeakProviderModel.FluxBukolaEn,
                "flux-camille-fr" => DeepgramSpeakProviderModel.FluxCamilleFr,
                "flux-carmen-es" => DeepgramSpeakProviderModel.FluxCarmenEs,
                "flux-catarina-pt" => DeepgramSpeakProviderModel.FluxCatarinaPt,
                "flux-cecilia-es" => DeepgramSpeakProviderModel.FluxCeciliaEs,
                "flux-charlotta-sv" => DeepgramSpeakProviderModel.FluxCharlottaSv,
                "flux-chiara-it" => DeepgramSpeakProviderModel.FluxChiaraIt,
                "flux-chiaying-zh" => DeepgramSpeakProviderModel.FluxChiayingZh,
                "flux-chloe-fr" => DeepgramSpeakProviderModel.FluxChloeFr,
                "flux-christian-de" => DeepgramSpeakProviderModel.FluxChristianDe,
                "flux-ciara-en" => DeepgramSpeakProviderModel.FluxCiaraEn,
                "flux-claire-en" => DeepgramSpeakProviderModel.FluxClaireEn,
                "flux-clark-en" => DeepgramSpeakProviderModel.FluxClarkEn,
                "flux-claudia-pt" => DeepgramSpeakProviderModel.FluxClaudiaPt,
                "flux-cliff-en" => DeepgramSpeakProviderModel.FluxCliffEn,
                "flux-cole-en" => DeepgramSpeakProviderModel.FluxColeEn,
                "flux-colin-en" => DeepgramSpeakProviderModel.FluxColinEn,
                "flux-conor-en" => DeepgramSpeakProviderModel.FluxConorEn,
                "flux-cosmin-ro" => DeepgramSpeakProviderModel.FluxCosminRo,
                "flux-dalibor-hr" => DeepgramSpeakProviderModel.FluxDaliborHr,
                "flux-danijela-hr" => DeepgramSpeakProviderModel.FluxDanijelaHr,
                "flux-dawit-en" => DeepgramSpeakProviderModel.FluxDawitEn,
                "flux-declan-en" => DeepgramSpeakProviderModel.FluxDeclanEn,
                "flux-deepa-en" => DeepgramSpeakProviderModel.FluxDeepaEn,
                "flux-deepak-en" => DeepgramSpeakProviderModel.FluxDeepakEn,
                "flux-denise-en" => DeepgramSpeakProviderModel.FluxDeniseEn,
                "flux-dennis-en" => DeepgramSpeakProviderModel.FluxDennisEn,
                "flux-denys-uk" => DeepgramSpeakProviderModel.FluxDenysUk,
                "flux-desislava-bg" => DeepgramSpeakProviderModel.FluxDesislavaBg,
                "flux-devon-en" => DeepgramSpeakProviderModel.FluxDevonEn,
                "flux-dewi-id" => DeepgramSpeakProviderModel.FluxDewiId,
                "flux-diane-en" => DeepgramSpeakProviderModel.FluxDianeEn,
                "flux-dilek-tr" => DeepgramSpeakProviderModel.FluxDilekTr,
                "flux-dirk-nl" => DeepgramSpeakProviderModel.FluxDirkNl,
                "flux-divya-hi" => DeepgramSpeakProviderModel.FluxDivyaHi,
                "flux-domagoj-hr" => DeepgramSpeakProviderModel.FluxDomagojHr,
                "flux-dominika-sk" => DeepgramSpeakProviderModel.FluxDominikaSk,
                "flux-donovan-en" => DeepgramSpeakProviderModel.FluxDonovanEn,
                "flux-douglas-en" => DeepgramSpeakProviderModel.FluxDouglasEn,
                "flux-drew-en" => DeepgramSpeakProviderModel.FluxDrewEn,
                "flux-drita-en" => DeepgramSpeakProviderModel.FluxDritaEn,
                "flux-duvan-es" => DeepgramSpeakProviderModel.FluxDuvanEs,
                "flux-ecem-tr" => DeepgramSpeakProviderModel.FluxEcemTr,
                "flux-edgars-lv" => DeepgramSpeakProviderModel.FluxEdgarsLv,
                "flux-eduardo-es" => DeepgramSpeakProviderModel.FluxEduardoEs,
                "flux-elijah-en" => DeepgramSpeakProviderModel.FluxElijahEn,
                "flux-elise-en" => DeepgramSpeakProviderModel.FluxEliseEn,
                "flux-elmarie-en" => DeepgramSpeakProviderModel.FluxElmarieEn,
                "flux-emre-tr" => DeepgramSpeakProviderModel.FluxEmreTr,
                "flux-erlend-no" => DeepgramSpeakProviderModel.FluxErlendNo,
                "flux-ernesto-es" => DeepgramSpeakProviderModel.FluxErnestoEs,
                "flux-espen-no" => DeepgramSpeakProviderModel.FluxEspenNo,
                "flux-eszter-hu" => DeepgramSpeakProviderModel.FluxEszterHu,
                "flux-eunji-ko" => DeepgramSpeakProviderModel.FluxEunjiKo,
                "flux-ewa-pl" => DeepgramSpeakProviderModel.FluxEwaPl,
                "flux-fajar-id" => DeepgramSpeakProviderModel.FluxFajarId,
                "flux-farah-en" => DeepgramSpeakProviderModel.FluxFarahEn,
                "flux-federico-it" => DeepgramSpeakProviderModel.FluxFedericoIt,
                "flux-fernanda-es" => DeepgramSpeakProviderModel.FluxFernandaEs,
                "flux-fiorella-es" => DeepgramSpeakProviderModel.FluxFiorellaEs,
                "flux-fitri-id" => DeepgramSpeakProviderModel.FluxFitriId,
                "flux-fleur-nl" => DeepgramSpeakProviderModel.FluxFleurNl,
                "flux-florence-en" => DeepgramSpeakProviderModel.FluxFlorenceEn,
                "flux-florian-fr" => DeepgramSpeakProviderModel.FluxFlorianFr,
                "flux-frida-sv" => DeepgramSpeakProviderModel.FluxFridaSv,
                "flux-gemma-en" => DeepgramSpeakProviderModel.FluxGemmaEn,
                "flux-gergana-bg" => DeepgramSpeakProviderModel.FluxGerganaBg,
                "flux-gina-en" => DeepgramSpeakProviderModel.FluxGinaEn,
                "flux-giorgio-en" => DeepgramSpeakProviderModel.FluxGiorgioEn,
                "flux-giorgio-it" => DeepgramSpeakProviderModel.FluxGiorgioIt,
                "flux-gizem-tr" => DeepgramSpeakProviderModel.FluxGizemTr,
                "flux-goda-lt" => DeepgramSpeakProviderModel.FluxGodaLt,
                "flux-gokul-ta" => DeepgramSpeakProviderModel.FluxGokulTa,
                "flux-gregor-sl" => DeepgramSpeakProviderModel.FluxGregorSl,
                "flux-gunel-en" => DeepgramSpeakProviderModel.FluxGunelEn,
                "flux-gustavo-es" => DeepgramSpeakProviderModel.FluxGustavoEs,
                "flux-hal-en" => DeepgramSpeakProviderModel.FluxHalEn,
                "flux-haley-en" => DeepgramSpeakProviderModel.FluxHaleyEn,
                "flux-hannah-en" => DeepgramSpeakProviderModel.FluxHannahEn,
                "flux-hao-en" => DeepgramSpeakProviderModel.FluxHaoEn,
                "flux-haoran-zh" => DeepgramSpeakProviderModel.FluxHaoranZh,
                "flux-harpreet-en" => DeepgramSpeakProviderModel.FluxHarpreetEn,
                "flux-harriet-en" => DeepgramSpeakProviderModel.FluxHarrietEn,
                "flux-hayato-ja" => DeepgramSpeakProviderModel.FluxHayatoJa,
                "flux-haziq-ms" => DeepgramSpeakProviderModel.FluxHaziqMs,
                "flux-heather-en" => DeepgramSpeakProviderModel.FluxHeatherEn,
                "flux-hendrik-en" => DeepgramSpeakProviderModel.FluxHendrikEn,
                "flux-hetal-gu" => DeepgramSpeakProviderModel.FluxHetalGu,
                "flux-hoa-en" => DeepgramSpeakProviderModel.FluxHoaEn,
                "flux-hoa-vi" => DeepgramSpeakProviderModel.FluxHoaVi,
                "flux-holly-en" => DeepgramSpeakProviderModel.FluxHollyEn,
                "flux-hugo-pt" => DeepgramSpeakProviderModel.FluxHugoPt,
                "flux-hyunwoo-ko" => DeepgramSpeakProviderModel.FluxHyunwooKo,
                "flux-ida-no" => DeepgramSpeakProviderModel.FluxIdaNo,
                "flux-ingrid-en" => DeepgramSpeakProviderModel.FluxIngridEn,
                "flux-ioana-ro" => DeepgramSpeakProviderModel.FluxIoanaRo,
                "flux-irene-nl" => DeepgramSpeakProviderModel.FluxIreneNl,
                "flux-ishrat-bn" => DeepgramSpeakProviderModel.FluxIshratBn,
                "flux-izzah-ms" => DeepgramSpeakProviderModel.FluxIzzahMs,
                "flux-jack-en" => DeepgramSpeakProviderModel.FluxJackEn,
                "flux-jaime-es" => DeepgramSpeakProviderModel.FluxJaimeEs,
                "flux-jakub-cs" => DeepgramSpeakProviderModel.FluxJakubCs,
                "flux-jamila-en" => DeepgramSpeakProviderModel.FluxJamilaEn,
                "flux-janine-de" => DeepgramSpeakProviderModel.FluxJanineDe,
                "flux-jasna-hr" => DeepgramSpeakProviderModel.FluxJasnaHr,
                "flux-jerome-tl" => DeepgramSpeakProviderModel.FluxJeromeTl,
                "flux-jess-en" => DeepgramSpeakProviderModel.FluxJessEn,
                "flux-jian-zh" => DeepgramSpeakProviderModel.FluxJianZh,
                "flux-jiayi-en" => DeepgramSpeakProviderModel.FluxJiayiEn,
                "flux-jie-zh" => DeepgramSpeakProviderModel.FluxJieZh,
                "flux-jignesh-gu" => DeepgramSpeakProviderModel.FluxJigneshGu,
                "flux-jomar-tl" => DeepgramSpeakProviderModel.FluxJomarTl,
                "flux-jordan-en" => DeepgramSpeakProviderModel.FluxJordanEn,
                "flux-jordi-ca" => DeepgramSpeakProviderModel.FluxJordiCa,
                "flux-josipa-hr" => DeepgramSpeakProviderModel.FluxJosipaHr,
                "flux-judit-ca" => DeepgramSpeakProviderModel.FluxJuditCa,
                "flux-julien-fr" => DeepgramSpeakProviderModel.FluxJulienFr,
                "flux-juraj-sk" => DeepgramSpeakProviderModel.FluxJurajSk,
                "flux-justyna-pl" => DeepgramSpeakProviderModel.FluxJustynaPl,
                "flux-jyoti-hi" => DeepgramSpeakProviderModel.FluxJyotiHi,
                "flux-kacper-pl" => DeepgramSpeakProviderModel.FluxKacperPl,
                "flux-kai-en" => DeepgramSpeakProviderModel.FluxKaiEn,
                "flux-kamran-en" => DeepgramSpeakProviderModel.FluxKamranEn,
                "flux-karim-en" => DeepgramSpeakProviderModel.FluxKarimEn,
                "flux-katja-sl" => DeepgramSpeakProviderModel.FluxKatjaSl,
                "flux-katya-en" => DeepgramSpeakProviderModel.FluxKatyaEn,
                "flux-kavya-ta" => DeepgramSpeakProviderModel.FluxKavyaTa,
                "flux-kelsey-en" => DeepgramSpeakProviderModel.FluxKelseyEn,
                "flux-kinga-hu" => DeepgramSpeakProviderModel.FluxKingaHu,
                "flux-kirill-ru" => DeepgramSpeakProviderModel.FluxKirillRu,
                "flux-kirsi-fi" => DeepgramSpeakProviderModel.FluxKirsiFi,
                "flux-kit-en" => DeepgramSpeakProviderModel.FluxKitEn,
                "flux-klara-en" => DeepgramSpeakProviderModel.FluxKlaraEn,
                "flux-kofi-en" => DeepgramSpeakProviderModel.FluxKofiEn,
                "flux-konrad-pl" => DeepgramSpeakProviderModel.FluxKonradPl,
                "flux-kostas-el" => DeepgramSpeakProviderModel.FluxKostasEl,
                "flux-krista-en" => DeepgramSpeakProviderModel.FluxKristaEn,
                "flux-kuanyu-zh" => DeepgramSpeakProviderModel.FluxKuanyuZh,
                "flux-leandro-pt" => DeepgramSpeakProviderModel.FluxLeandroPt,
                "flux-leon-en" => DeepgramSpeakProviderModel.FluxLeonEn,
                "flux-leonie-de" => DeepgramSpeakProviderModel.FluxLeonieDe,
                "flux-levan-en" => DeepgramSpeakProviderModel.FluxLevanEn,
                "flux-liezel-tl" => DeepgramSpeakProviderModel.FluxLiezelTl,
                "flux-lijuan-zh" => DeepgramSpeakProviderModel.FluxLijuanZh,
                "flux-lorena-en" => DeepgramSpeakProviderModel.FluxLorenaEn,
                "flux-lotte-nl" => DeepgramSpeakProviderModel.FluxLotteNl,
                "flux-lucie-en" => DeepgramSpeakProviderModel.FluxLucieEn,
                "flux-ludvig-sv" => DeepgramSpeakProviderModel.FluxLudvigSv,
                "flux-luke-en" => DeepgramSpeakProviderModel.FluxLukeEn,
                "flux-luuk-nl" => DeepgramSpeakProviderModel.FluxLuukNl,
                "flux-madhura-en" => DeepgramSpeakProviderModel.FluxMadhuraEn,
                "flux-maeve-en" => DeepgramSpeakProviderModel.FluxMaeveEn,
                "flux-magdalena-de" => DeepgramSpeakProviderModel.FluxMagdalenaDe,
                "flux-malalai-en" => DeepgramSpeakProviderModel.FluxMalalaiEn,
                "flux-mamun-bn" => DeepgramSpeakProviderModel.FluxMamunBn,
                "flux-manjunath-kn" => DeepgramSpeakProviderModel.FluxManjunathKn,
                "flux-manlok-zh" => DeepgramSpeakProviderModel.FluxManlokZh,
                "flux-manzi-en" => DeepgramSpeakProviderModel.FluxManziEn,
                "flux-marcelo-en" => DeepgramSpeakProviderModel.FluxMarceloEn,
                "flux-marcia-pt" => DeepgramSpeakProviderModel.FluxMarciaPt,
                "flux-marcus-en" => DeepgramSpeakProviderModel.FluxMarcusEn,
                "flux-margaret-en" => DeepgramSpeakProviderModel.FluxMargaretEn,
                "flux-mariana-pt" => DeepgramSpeakProviderModel.FluxMarianaPt,
                "flux-marta-pt" => DeepgramSpeakProviderModel.FluxMartaPt,
                "flux-martin-es" => DeepgramSpeakProviderModel.FluxMartinEs,
                "flux-mateus-pt" => DeepgramSpeakProviderModel.FluxMateusPt,
                "flux-mathieu-fr" => DeepgramSpeakProviderModel.FluxMathieuFr,
                "flux-matteo-it" => DeepgramSpeakProviderModel.FluxMatteoIt,
                "flux-mauricio-es" => DeepgramSpeakProviderModel.FluxMauricioEs,
                "flux-maxim-ru" => DeepgramSpeakProviderModel.FluxMaximRu,
                "flux-maya-en" => DeepgramSpeakProviderModel.FluxMayaEn,
                "flux-mbali-en" => DeepgramSpeakProviderModel.FluxMbaliEn,
                "flux-meena-en" => DeepgramSpeakProviderModel.FluxMeenaEn,
                "flux-meghan-en" => DeepgramSpeakProviderModel.FluxMeghanEn,
                "flux-mehmet-tr" => DeepgramSpeakProviderModel.FluxMehmetTr,
                "flux-miguel-pt" => DeepgramSpeakProviderModel.FluxMiguelPt,
                "flux-mihaela-hr" => DeepgramSpeakProviderModel.FluxMihaelaHr,
                "flux-mikel-en" => DeepgramSpeakProviderModel.FluxMikelEn,
                "flux-mikhail-ru" => DeepgramSpeakProviderModel.FluxMikhailRu,
                "flux-mikyung-ko" => DeepgramSpeakProviderModel.FluxMikyungKo,
                "flux-miles-en" => DeepgramSpeakProviderModel.FluxMilesEn,
                "flux-minh-vi" => DeepgramSpeakProviderModel.FluxMinhVi,
                "flux-minjun-ko" => DeepgramSpeakProviderModel.FluxMinjunKo,
                "flux-modou-en" => DeepgramSpeakProviderModel.FluxModouEn,
                "flux-monique-nl" => DeepgramSpeakProviderModel.FluxMoniqueNl,
                "flux-moritz-de" => DeepgramSpeakProviderModel.FluxMoritzDe,
                "flux-nadine-de" => DeepgramSpeakProviderModel.FluxNadineDe,
                "flux-nandini-en" => DeepgramSpeakProviderModel.FluxNandiniEn,
                "flux-nasreen-en" => DeepgramSpeakProviderModel.FluxNasreenEn,
                "flux-natalia-ru" => DeepgramSpeakProviderModel.FluxNataliaRu,
                "flux-naveen-en" => DeepgramSpeakProviderModel.FluxNaveenEn,
                "flux-neringa-lt" => DeepgramSpeakProviderModel.FluxNeringaLt,
                "flux-niels-nl" => DeepgramSpeakProviderModel.FluxNielsNl,
                "flux-nikhil-hi" => DeepgramSpeakProviderModel.FluxNikhilHi,
                "flux-nikolai-ru" => DeepgramSpeakProviderModel.FluxNikolaiRu,
                "flux-noel-tl" => DeepgramSpeakProviderModel.FluxNoelTl,
                "flux-nora-en" => DeepgramSpeakProviderModel.FluxNoraEn,
                "flux-nozomi-ja" => DeepgramSpeakProviderModel.FluxNozomiJa,
                "flux-olga-ru" => DeepgramSpeakProviderModel.FluxOlgaRu,
                "flux-omar-en" => DeepgramSpeakProviderModel.FluxOmarEn,
                "flux-oskar-sv" => DeepgramSpeakProviderModel.FluxOskarSv,
                "flux-paige-en" => DeepgramSpeakProviderModel.FluxPaigeEn,
                "flux-pallavi-hi" => DeepgramSpeakProviderModel.FluxPallaviHi,
                "flux-paola-it" => DeepgramSpeakProviderModel.FluxPaolaIt,
                "flux-pascal-en" => DeepgramSpeakProviderModel.FluxPascalEn,
                "flux-patricia-es" => DeepgramSpeakProviderModel.FluxPatriciaEs,
                "flux-pavan-te" => DeepgramSpeakProviderModel.FluxPavanTe,
                "flux-pedro-pt" => DeepgramSpeakProviderModel.FluxPedroPt,
                "flux-pernille-da" => DeepgramSpeakProviderModel.FluxPernilleDa,
                "flux-pierre-fr" => DeepgramSpeakProviderModel.FluxPierreFr,
                "flux-pilar-es" => DeepgramSpeakProviderModel.FluxPilarEs,
                "flux-polina-ru" => DeepgramSpeakProviderModel.FluxPolinaRu,
                "flux-pontus-sv" => DeepgramSpeakProviderModel.FluxPontusSv,
                "flux-pooja-mr" => DeepgramSpeakProviderModel.FluxPoojaMr,
                "flux-prachi-hi" => DeepgramSpeakProviderModel.FluxPrachiHi,
                "flux-pratik-mr" => DeepgramSpeakProviderModel.FluxPratikMr,
                "flux-priya-en" => DeepgramSpeakProviderModel.FluxPriyaEn,
                "flux-rafael-es" => DeepgramSpeakProviderModel.FluxRafaelEs,
                "flux-raffaele-en" => DeepgramSpeakProviderModel.FluxRaffaeleEn,
                "flux-rahul-hi" => DeepgramSpeakProviderModel.FluxRahulHi,
                "flux-rajesh-en" => DeepgramSpeakProviderModel.FluxRajeshEn,
                "flux-rajesh-hi" => DeepgramSpeakProviderModel.FluxRajeshHi,
                "flux-ramon-en" => DeepgramSpeakProviderModel.FluxRamonEn,
                "flux-ranjit-en" => DeepgramSpeakProviderModel.FluxRanjitEn,
                "flux-rasmus-da" => DeepgramSpeakProviderModel.FluxRasmusDa,
                "flux-ravi-te" => DeepgramSpeakProviderModel.FluxRaviTe,
                "flux-ray-en" => DeepgramSpeakProviderModel.FluxRayEn,
                "flux-renato-pt" => DeepgramSpeakProviderModel.FluxRenatoPt,
                "flux-renee-en" => DeepgramSpeakProviderModel.FluxReneeEn,
                "flux-reza-en" => DeepgramSpeakProviderModel.FluxRezaEn,
                "flux-ricardo-en" => DeepgramSpeakProviderModel.FluxRicardoEn,
                "flux-ricardo-pt" => DeepgramSpeakProviderModel.FluxRicardoPt,
                "flux-rikke-da" => DeepgramSpeakProviderModel.FluxRikkeDa,
                "flux-rina-en" => DeepgramSpeakProviderModel.FluxRinaEn,
                "flux-ritu-hi" => DeepgramSpeakProviderModel.FluxRituHi,
                "flux-riya-en" => DeepgramSpeakProviderModel.FluxRiyaEn,
                "flux-rizky-id" => DeepgramSpeakProviderModel.FluxRizkyId,
                "flux-robbie-en" => DeepgramSpeakProviderModel.FluxRobbieEn,
                "flux-roberto-pt" => DeepgramSpeakProviderModel.FluxRobertoPt,
                "flux-robyn-en" => DeepgramSpeakProviderModel.FluxRobynEn,
                "flux-rocco-it" => DeepgramSpeakProviderModel.FluxRoccoIt,
                "flux-rodrigo-pt" => DeepgramSpeakProviderModel.FluxRodrigoPt,
                "flux-rohan-en" => DeepgramSpeakProviderModel.FluxRohanEn,
                "flux-rolf-de" => DeepgramSpeakProviderModel.FluxRolfDe,
                "flux-ross-en" => DeepgramSpeakProviderModel.FluxRossEn,
                "flux-roya-en" => DeepgramSpeakProviderModel.FluxRoyaEn,
                "flux-ruben-nl" => DeepgramSpeakProviderModel.FluxRubenNl,
                "flux-rufus-en" => DeepgramSpeakProviderModel.FluxRufusEn,
                "flux-rukundo-en" => DeepgramSpeakProviderModel.FluxRukundoEn,
                "flux-russ-en" => DeepgramSpeakProviderModel.FluxRussEn,
                "flux-sabbir-bn" => DeepgramSpeakProviderModel.FluxSabbirBn,
                "flux-saima-en" => DeepgramSpeakProviderModel.FluxSaimaEn,
                "flux-sandip-en" => DeepgramSpeakProviderModel.FluxSandipEn,
                "flux-sandy-en" => DeepgramSpeakProviderModel.FluxSandyEn,
                "flux-sanne-nl" => DeepgramSpeakProviderModel.FluxSanneNl,
                "flux-sasha-en" => DeepgramSpeakProviderModel.FluxSashaEn,
                "flux-sayaka-ja" => DeepgramSpeakProviderModel.FluxSayakaJa,
                "flux-sean-en" => DeepgramSpeakProviderModel.FluxSeanEn,
                "flux-selma-en" => DeepgramSpeakProviderModel.FluxSelmaEn,
                "flux-sergei-en" => DeepgramSpeakProviderModel.FluxSergeiEn,
                "flux-serkan-tr" => DeepgramSpeakProviderModel.FluxSerkanTr,
                "flux-sharon-en" => DeepgramSpeakProviderModel.FluxSharonEn,
                "flux-shreya-hi" => DeepgramSpeakProviderModel.FluxShreyaHi,
                "flux-shufen-zh" => DeepgramSpeakProviderModel.FluxShufenZh,
                "flux-shuvo-bn" => DeepgramSpeakProviderModel.FluxShuvoBn,
                "flux-sienna-en" => DeepgramSpeakProviderModel.FluxSiennaEn,
                "flux-signe-no" => DeepgramSpeakProviderModel.FluxSigneNo,
                "flux-silje-no" => DeepgramSpeakProviderModel.FluxSiljeNo,
                "flux-siya-en" => DeepgramSpeakProviderModel.FluxSiyaEn,
                "flux-smriti-en" => DeepgramSpeakProviderModel.FluxSmritiEn,
                "flux-sneha-mr" => DeepgramSpeakProviderModel.FluxSnehaMr,
                "flux-sofia-it" => DeepgramSpeakProviderModel.FluxSofiaIt,
                "flux-solomiya-uk" => DeepgramSpeakProviderModel.FluxSolomiyaUk,
                "flux-sonja-de" => DeepgramSpeakProviderModel.FluxSonjaDe,
                "flux-soojin-ko" => DeepgramSpeakProviderModel.FluxSoojinKo,
                "flux-sora-en" => DeepgramSpeakProviderModel.FluxSoraEn,
                "flux-sowmya-ta" => DeepgramSpeakProviderModel.FluxSowmyaTa,
                "flux-sravani-te" => DeepgramSpeakProviderModel.FluxSravaniTe,
                "flux-stefano-it" => DeepgramSpeakProviderModel.FluxStefanoIt,
                "flux-steph-en" => DeepgramSpeakProviderModel.FluxStephEn,
                "flux-steve-en" => DeepgramSpeakProviderModel.FluxSteveEn,
                "flux-sumaiya-bn" => DeepgramSpeakProviderModel.FluxSumaiyaBn,
                "flux-sungmin-ko" => DeepgramSpeakProviderModel.FluxSungminKo,
                "flux-sunita-hi" => DeepgramSpeakProviderModel.FluxSunitaHi,
                "flux-sven-de" => DeepgramSpeakProviderModel.FluxSvenDe,
                "flux-tamara-en" => DeepgramSpeakProviderModel.FluxTamaraEn,
                "flux-tanner-en" => DeepgramSpeakProviderModel.FluxTannerEn,
                "flux-tara-en" => DeepgramSpeakProviderModel.FluxTaraEn,
                "flux-teemu-fi" => DeepgramSpeakProviderModel.FluxTeemuFi,
                "flux-tegan-en" => DeepgramSpeakProviderModel.FluxTeganEn,
                "flux-teguh-id" => DeepgramSpeakProviderModel.FluxTeguhId,
                "flux-tekla-en" => DeepgramSpeakProviderModel.FluxTeklaEn,
                "flux-thandi-en" => DeepgramSpeakProviderModel.FluxThandiEn,
                "flux-thierry-fr" => DeepgramSpeakProviderModel.FluxThierryFr,
                "flux-tiago-en" => DeepgramSpeakProviderModel.FluxTiagoEn,
                "flux-tibor-hu" => DeepgramSpeakProviderModel.FluxTiborHu,
                "flux-tobi-en" => DeepgramSpeakProviderModel.FluxTobiEn,
                "flux-tobias-de" => DeepgramSpeakProviderModel.FluxTobiasDe,
                "flux-tomas-es" => DeepgramSpeakProviderModel.FluxTomasEs,
                "flux-triin-et" => DeepgramSpeakProviderModel.FluxTriinEt,
                "flux-trisha-tl" => DeepgramSpeakProviderModel.FluxTrishaTl,
                "flux-usman-ur" => DeepgramSpeakProviderModel.FluxUsmanUr,
                "flux-valentina-es" => DeepgramSpeakProviderModel.FluxValentinaEs,
                "flux-vanessa-en" => DeepgramSpeakProviderModel.FluxVanessaEn,
                "flux-vedran-hr" => DeepgramSpeakProviderModel.FluxVedranHr,
                "flux-veerle-nl" => DeepgramSpeakProviderModel.FluxVeerleNl,
                "flux-vegard-no" => DeepgramSpeakProviderModel.FluxVegardNo,
                "flux-verena-de" => DeepgramSpeakProviderModel.FluxVerenaDe,
                "flux-veronique-fr" => DeepgramSpeakProviderModel.FluxVeroniqueFr,
                "flux-vikram-hi" => DeepgramSpeakProviderModel.FluxVikramHi,
                "flux-vincenzo-it" => DeepgramSpeakProviderModel.FluxVincenzoIt,
                "flux-vinoth-ta" => DeepgramSpeakProviderModel.FluxVinothTa,
                "flux-vito-it" => DeepgramSpeakProviderModel.FluxVitoIt,
                "flux-vladimir-ru" => DeepgramSpeakProviderModel.FluxVladimirRu,
                "flux-wade-en" => DeepgramSpeakProviderModel.FluxWadeEn,
                "flux-warren-en" => DeepgramSpeakProviderModel.FluxWarrenEn,
                "flux-wenbo-zh" => DeepgramSpeakProviderModel.FluxWenboZh,
                "flux-wenjing-zh" => DeepgramSpeakProviderModel.FluxWenjingZh,
                "flux-werner-en" => DeepgramSpeakProviderModel.FluxWernerEn,
                "flux-wes-en" => DeepgramSpeakProviderModel.FluxWesEn,
                "flux-wilma-sv" => DeepgramSpeakProviderModel.FluxWilmaSv,
                "flux-yannick-de" => DeepgramSpeakProviderModel.FluxYannickDe,
                "flux-yared-en" => DeepgramSpeakProviderModel.FluxYaredEn,
                "flux-yasmine-fr" => DeepgramSpeakProviderModel.FluxYasmineFr,
                "flux-yawen-zh" => DeepgramSpeakProviderModel.FluxYawenZh,
                "flux-ysabel-es" => DeepgramSpeakProviderModel.FluxYsabelEs,
                "flux-yue-en" => DeepgramSpeakProviderModel.FluxYueEn,
                "flux-yuting-zh" => DeepgramSpeakProviderModel.FluxYutingZh,
                "flux-yvonne-nl" => DeepgramSpeakProviderModel.FluxYvonneNl,
                "flux-zeynep-en" => DeepgramSpeakProviderModel.FluxZeynepEn,
                "flux-zeynep-tr" => DeepgramSpeakProviderModel.FluxZeynepTr,
                "flux-zhen-zh" => DeepgramSpeakProviderModel.FluxZhenZh,
                "flux-zoe-en" => DeepgramSpeakProviderModel.FluxZoeEn,
                "flux-zoran-en" => DeepgramSpeakProviderModel.FluxZoranEn,
                "flux-zuzanna-pl" => DeepgramSpeakProviderModel.FluxZuzannaPl,
                _ => null,
            };
        }
    }
}