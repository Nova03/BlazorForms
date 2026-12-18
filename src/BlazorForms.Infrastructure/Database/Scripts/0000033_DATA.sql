INSERT INTO form_status (status_id, requires_approval, is_completed, sort_order) VALUES
(1, 'Offen', 'Neue und unbearbeitete Formulareinträge.' FALSE, FALSE, 1),
(2, 'Warten auf Freigabe', 'Formulareinträge die derzeit noch freigegeben werden müssen.' TRUE, FALSE, 2),
(3, 'In Bearbeitung', 'Wird zurzeit durch einen Formularmanager bearbeitet.' FALSE, FALSE, 3),
(4, 'Erledigt', 'Vollständig bearbeitete und abgeschlossene Formulareinträge.' FALSE, TRUE, 4);
