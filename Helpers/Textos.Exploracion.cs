namespace PHANTEL.Helpers
{
    // Orden de los idiomas en cada línea: es, en, fr, pt, de, it, zh
    public static partial class Textos
    {
        private static void CargarExploracion()
        {
            // ----- Comunes -----
            A("com_exito", "Éxito", "Success", "Succès", "Sucesso", "Erfolg", "Fatto", "成功");
            A("com_error", "Error", "Error", "Erreur", "Erro", "Fehler", "Errore", "错误");
            A("nuevo", "Nuevo", "New", "Nouveau", "Novo", "Neu", "Nuovo", "新");
            A("mod_dom", "A domicilio", "Home visits", "À domicile", "A domicílio", "Hausbesuche", "A domicilio", "上门服务");
            A("mod_local", "En local fijo", "In a shop", "En atelier", "Em local fixo", "In der Werkstatt", "In sede fissa", "固定店铺");
            A("mod_ambos", "Local y domicilio", "Shop and home visits", "Atelier et domicile", "Local e domicílio", "Werkstatt und Hausbesuche", "Sede e domicilio", "店铺和上门");

            // ----- Barra inferior -----
            A("tab_explorar", "Explorar", "Explore", "Explorer", "Explorar", "Entdecken", "Esplora", "探索");
            A("tab_miscitas", "Mis Citas", "My Appointments", "Mes rendez-vous", "Meus agendamentos", "Meine Termine", "I miei appuntamenti", "我的预约");

            // ----- Pantalla de Exploración -----
            A("exp_conducta", "Aviso de Conducta PHANTEL", "PHANTEL Conduct Notice", "Avis de conduite PHANTEL", "Aviso de Conduta PHANTEL", "PHANTEL-Verhaltenshinweis", "Avviso di condotta PHANTEL", "PHANTEL 行为提醒");
            A("exp_entendido", "Entendido", "Got it", "Compris", "Entendido", "Verstanden", "Capito", "知道了");
            A("exp_subtitulo", "¿Qué necesitas arreglar hoy?", "What do you need fixed today?", "Que devez-vous faire réparer aujourd'hui ?", "O que você precisa consertar hoje?", "Was muss heute repariert werden?", "Cosa devi riparare oggi?", "今天需要修什么？");
            A("exp_hola", "Hola, {0}", "Hello, {0}", "Bonjour, {0}", "Olá, {0}", "Hallo, {0}", "Ciao, {0}", "你好，{0}");
            A("exp_buscar", "Buscar por nombre u oficio", "Search by name or trade", "Rechercher par nom ou métier", "Buscar por nome ou ofício", "Nach Name oder Beruf suchen", "Cerca per nome o mestiere", "按姓名或工种搜索");
            A("exp_atencion", "Atención", "Service", "Mode", "Atendimento", "Leistung", "Servizio", "服务方式");
            A("exp_ordenar", "Ordenar", "Sort", "Trier", "Ordenar", "Sortieren", "Ordina", "排序");
            A("exp_vacio", "No hay técnicos disponibles con esos filtros.", "No technicians available with those filters.", "Aucun technicien disponible avec ces filtres.", "Não há técnicos disponíveis com esses filtros.", "Keine Techniker mit diesen Filtern verfügbar.", "Nessun tecnico disponibile con questi filtri.", "没有符合筛选条件的技师。");
            A("exp_verificado", "Verificado", "Verified", "Vérifié", "Verificado", "Verifiziert", "Verificato", "已认证");
            A("exp_verlocal", "Ver local", "View shop", "Voir l'atelier", "Ver local", "Standort ansehen", "Vedi sede", "查看店铺");
            A("exp_todas", "Todas", "All", "Toutes", "Todas", "Alle", "Tutte", "全部");
            A("exp_ord_recomendados", "Recomendados", "Recommended", "Recommandés", "Recomendados", "Empfohlen", "Consigliati", "推荐");
            A("exp_ord_mejor", "Mejor calificados", "Top rated", "Mieux notés", "Mais bem avaliados", "Bestbewertet", "Meglio valutati", "评分最高");
            A("exp_ord_cercanos", "Más cercanos", "Nearest", "Les plus proches", "Mais próximos", "Am nächsten", "Più vicini", "距离最近");
            A("exp_ordenar_titulo", "Ordenar técnicos por:", "Sort technicians by:", "Trier les techniciens par :", "Ordenar técnicos por:", "Techniker sortieren nach:", "Ordina i tecnici per:", "技师排序方式：");
            A("exp_tipo_atencion", "Tipo de atención", "Service type", "Type d'intervention", "Tipo de atendimento", "Art der Leistung", "Tipo di servizio", "服务类型");
            A("exp_ubic_no", "Ubicación no disponible", "Location unavailable", "Position indisponible", "Localização indisponível", "Standort nicht verfügbar", "Posizione non disponibile", "无法获取位置");
            A("exp_ubic_msg", "No pudimos obtener tu ubicación. Activa el permiso para ordenar por cercanía.", "We could not get your location. Enable the permission to sort by distance.", "Impossible d'obtenir votre position. Activez l'autorisation pour trier par proximité.", "Não conseguimos obter sua localização. Ative a permissão para ordenar por proximidade.", "Ihr Standort konnte nicht ermittelt werden. Aktivieren Sie die Berechtigung, um nach Entfernung zu sortieren.", "Non siamo riusciti a ottenere la tua posizione. Attiva l'autorizzazione per ordinare per vicinanza.", "无法获取您的位置。请开启权限以按距离排序。");

            // ----- Perfil del técnico y reseñas -----
            A("perfil_titulo", "Perfil del técnico", "Technician profile", "Profil du technicien", "Perfil do técnico", "Techniker-Profil", "Profilo del tecnico", "技师资料");
            A("perfil_ubicacion", "Ubicación del local", "Shop location", "Emplacement de l'atelier", "Localização do local", "Standort der Werkstatt", "Posizione della sede", "店铺位置");
            A("perfil_horario", "Horario: {0}", "Hours: {0}", "Horaires : {0}", "Horário: {0}", "Öffnungszeiten: {0}", "Orario: {0}", "营业时间：{0}");
            A("perfil_nuevo_tec", "Técnico nuevo en PHANTEL", "New technician on PHANTEL", "Nouveau technicien sur PHANTEL", "Técnico novo no PHANTEL", "Neuer Techniker bei PHANTEL", "Nuovo tecnico su PHANTEL", "PHANTEL 新技师");
            A("perfil_resenas_titulo", "Reseñas de clientes", "Customer reviews", "Avis des clients", "Avaliações de clientes", "Kundenbewertungen", "Recensioni dei clienti", "客户评价");
            A("perfil_sin_resenas", "Todavía no tiene reseñas.", "No reviews yet.", "Pas encore d'avis.", "Ainda não tem avaliações.", "Noch keine Bewertungen.", "Ancora nessuna recensione.", "暂无评价。");
            A("perfil_solicitar", "Solicitar servicio", "Request service", "Demander un service", "Solicitar serviço", "Service anfragen", "Richiedi servizio", "申请服务");
            A("perfil_cargando", "Cargando reseñas...", "Loading reviews...", "Chargement des avis...", "Carregando avaliações...", "Bewertungen werden geladen...", "Caricamento recensioni...", "正在加载评价...");
            A("perfil_una_resena", "1 reseña", "1 review", "1 avis", "1 avaliação", "1 Bewertung", "1 recensione", "1 条评价");
            A("perfil_n_resenas", "{0} reseñas", "{0} reviews", "{0} avis", "{0} avaliações", "{0} Bewertungen", "{0} recensioni", "{0} 条评价");
            A("perfil_aun_sin", "Aún sin reseñas", "No reviews yet", "Pas encore d'avis", "Ainda sem avaliações", "Noch keine Bewertungen", "Ancora nessuna recensione", "暂无评价");
            A("resena_cliente", "Cliente", "Customer", "Client", "Cliente", "Kunde", "Cliente", "客户");
            A("resena_sin_comentario", "Sin comentario escrito.", "No written comment.", "Aucun commentaire écrit.", "Sem comentário escrito.", "Kein schriftlicher Kommentar.", "Nessun commento scritto.", "无文字评论。");
            A("cal_sin_resenas", "Sin reseñas aún", "No reviews yet", "Pas encore d'avis", "Sem avaliações ainda", "Noch keine Bewertungen", "Ancora nessuna recensione", "暂无评价");
            A("cal_una", "reseña", "review", "avis", "avaliação", "Bewertung", "recensione", "条评价");
            A("cal_varias", "reseñas", "reviews", "avis", "avaliações", "Bewertungen", "recensioni", "条评价");

            // ----- Oficios (nombre completo; en la base de datos se guardan en español) -----
            A("of_electricista", "Electricista", "Electrician", "Électricien", "Eletricista", "Elektriker", "Elettricista", "电工");
            A("of_plomero", "Plomero", "Plumber", "Plombier", "Encanador", "Klempner", "Idraulico", "水管工");
            A("of_mecanico_automotriz", "Mecánico automotriz", "Auto mechanic", "Mécanicien automobile", "Mecânico automotivo", "Kfz-Mechaniker", "Meccanico auto", "汽车机械师");
            A("of_tecnico_en_informatica", "Técnico en informática", "IT technician", "Technicien informatique", "Técnico de informática", "IT-Techniker", "Tecnico informatico", "信息技术技师");
            A("of_tecnico_en_refrigeracion", "Técnico en refrigeración", "Refrigeration technician", "Technicien en réfrigération", "Técnico em refrigeração", "Kältetechniker", "Tecnico della refrigerazione", "制冷技师");
            A("of_cerrajero", "Cerrajero", "Locksmith", "Serrurier", "Chaveiro", "Schlüsseldienst", "Fabbro", "锁匠");
            A("of_carpintero", "Carpintero", "Carpenter", "Menuisier", "Carpinteiro", "Tischler", "Falegname", "木工");
            A("of_tecnico_en_electronica", "Técnico en electrónica", "Electronics technician", "Technicien en électronique", "Técnico em eletrônica", "Elektroniker", "Tecnico elettronico", "电子技师");
            A("of_pintor", "Pintor", "Painter", "Peintre", "Pintor", "Maler", "Imbianchino", "油漆工");
            A("of_instalacion_de_redes", "Instalación de redes", "Network installation", "Installation de réseaux", "Instalação de redes", "Netzwerkinstallation", "Installazione di reti", "网络安装");
            A("of_albanil", "Albañil", "Bricklayer", "Maçon", "Pedreiro", "Maurer", "Muratore", "泥瓦匠");
            A("of_herrero", "Herrero", "Blacksmith", "Forgeron", "Ferreiro", "Schmied", "Ferraio", "铁匠");
            A("of_jardinero", "Jardinero", "Gardener", "Jardinier", "Jardineiro", "Gärtner", "Giardiniere", "园丁");
            A("of_plomero_destapa_canos", "Plomero destapa caños", "Drain cleaning plumber", "Plombier déboucheur", "Desentupidor de encanamentos", "Rohrreinigung", "Spurgo tubature", "管道疏通工");
            A("of_tecnico_en_paneles_solares", "Técnico en paneles solares", "Solar panel technician", "Technicien en panneaux solaires", "Técnico em painéis solares", "Solartechniker", "Tecnico pannelli solari", "太阳能板技师");
            A("of_tecnico_en_lavadoras_y_secadoras", "Técnico en lavadoras y secadoras", "Washer and dryer technician", "Technicien lave-linge et sèche-linge", "Técnico em lavadoras e secadoras", "Techniker für Waschmaschinen und Trockner", "Tecnico lavatrici e asciugatrici", "洗衣机烘干机技师");
            A("of_tecnico_en_aire_acondicionado", "Técnico en aire acondicionado", "Air conditioning technician", "Technicien en climatisation", "Técnico em ar-condicionado", "Klimatechniker", "Tecnico condizionatori", "空调技师");
            A("of_impermeabilizador", "Impermeabilizador", "Waterproofing specialist", "Spécialiste en étanchéité", "Impermeabilizador", "Abdichter", "Impermeabilizzatore", "防水工");
            A("of_yesero", "Yesero", "Plasterer", "Plâtrier", "Gesseiro", "Gipser", "Gessista", "石膏工");
            A("of_instalador_de_pisos", "Instalador de pisos", "Floor installer", "Poseur de sols", "Instalador de pisos", "Bodenleger", "Posatore di pavimenti", "地板安装工");
            A("of_tecnico_en_camaras_de_seguridad", "Técnico en cámaras de seguridad", "Security camera technician", "Technicien en caméras de sécurité", "Técnico em câmeras de segurança", "Techniker für Überwachungskameras", "Tecnico telecamere di sicurezza", "监控摄像头技师");
            A("of_gasfitero_gasero", "Gasfitero / Gasero", "Gas fitter", "Installateur gaz", "Gasista", "Gasinstallateur", "Installatore gas", "燃气工");
            A("of_tapicero", "Tapicero", "Upholsterer", "Tapissier", "Estofador", "Polsterer", "Tappezziere", "软包工");
            A("of_vidriero", "Vidriero", "Glazier", "Vitrier", "Vidraceiro", "Glaser", "Vetraio", "玻璃工");
            A("of_ebanista", "Ebanista", "Cabinetmaker", "Ébéniste", "Marceneiro", "Kunsttischler", "Ebanista", "细木工");
            A("of_tecnico_en_portones_automaticos", "Técnico en portones automáticos", "Automatic gate technician", "Technicien en portails automatiques", "Técnico em portões automáticos", "Techniker für automatische Tore", "Tecnico cancelli automatici", "自动门技师");
            A("of_instalador_de_paneles_de_yeso_drywall", "Instalador de paneles de yeso (Drywall)", "Drywall installer", "Installateur de plaques de plâtre", "Instalador de drywall", "Trockenbauer", "Installatore di cartongesso", "石膏板安装工");
            A("of_limpiador_de_cisternas", "Limpiador de cisternas", "Water tank cleaner", "Nettoyeur de citernes", "Limpador de cisternas", "Zisternenreiniger", "Pulitore di cisterne", "水箱清洁工");
            A("of_tecnico_en_telefonia_celular", "Técnico en telefonía celular", "Cell phone technician", "Technicien en téléphonie mobile", "Técnico em celulares", "Handy-Techniker", "Tecnico telefoni cellulari", "手机维修技师");
            A("of_especialista_en_control_de_plagas", "Especialista en control de plagas", "Pest control specialist", "Spécialiste en lutte antiparasitaire", "Especialista em controle de pragas", "Schädlingsbekämpfer", "Specialista in disinfestazione", "害虫防治专家");

            // ----- Oficios (nombre corto de las etiquetas de filtro) -----
            A("ofc_todos", "Todos", "All", "Tous", "Todos", "Alle", "Tutti", "全部");
            A("ofc_mecanico", "Mecánico", "Mechanic", "Mécanicien", "Mecânico", "Mechaniker", "Meccanico", "机械师");
            A("ofc_informatica", "Informática", "IT", "Informatique", "Informática", "IT", "Informatica", "信息技术");
            A("ofc_refrigeracion", "Refrigeración", "Refrigeration", "Réfrigération", "Refrigeração", "Kältetechnik", "Refrigerazione", "制冷");
            A("ofc_electronica", "Electrónica", "Electronics", "Électronique", "Eletrônica", "Elektronik", "Elettronica", "电子");
            A("ofc_redes", "Redes", "Networks", "Réseaux", "Redes", "Netzwerke", "Reti", "网络");
            A("ofc_destapa_canos", "Destapa caños", "Drains", "Débouchage", "Desentupimento", "Rohrreinigung", "Spurgo", "疏通");
            A("ofc_paneles_solares", "Paneles solares", "Solar panels", "Panneaux solaires", "Painéis solares", "Solaranlagen", "Pannelli solari", "太阳能板");
            A("ofc_lavadoras", "Lavadoras", "Washers", "Lave-linge", "Lavadoras", "Waschmaschinen", "Lavatrici", "洗衣机");
            A("ofc_aire_acond", "Aire acond.", "A/C", "Clim.", "Ar-cond.", "Klima", "Clima", "空调");
            A("ofc_imperm", "Imperm.", "Waterproofing", "Étanchéité", "Imperm.", "Abdichtung", "Impermeab.", "防水");
            A("ofc_pisos", "Pisos", "Flooring", "Sols", "Pisos", "Böden", "Pavimenti", "地板");
            A("ofc_camaras", "Cámaras", "Cameras", "Caméras", "Câmeras", "Kameras", "Telecamere", "摄像头");
            A("ofc_gas", "Gas", "Gas", "Gaz", "Gás", "Gas", "Gas", "燃气");
            A("ofc_portones", "Portones", "Gates", "Portails", "Portões", "Tore", "Cancelli", "自动门");
            A("ofc_drywall", "Drywall", "Drywall", "Plaques de plâtre", "Drywall", "Trockenbau", "Cartongesso", "石膏板");
            A("ofc_cisternas", "Cisternas", "Tanks", "Citernes", "Cisternas", "Zisternen", "Cisterne", "水箱");
            A("ofc_celulares", "Celulares", "Phones", "Téléphones", "Celulares", "Handys", "Telefoni", "手机");
            A("ofc_plagas", "Plagas", "Pests", "Nuisibles", "Pragas", "Schädlinge", "Parassiti", "虫害");
        }
    }
}
