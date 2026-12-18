INSERT INTO form_status (status_id, requires_approval, is_completed, sort_order) VALUES
(1, FALSE, FALSE, 1),
(2, TRUE, FALSE, 2),
(3, FALSE, FALSE, 3),
(4, FALSE, TRUE, 4);

INSERT INTO form_status_description (status_id, name, description) VALUES
(1, 'Offen', 'Neue und unbearbeitete Formulareinträge.'),
(2, 'Warten auf Freigabe', 'Formulareinträge die derzeit noch freigegeben werden müssen.'),
(3, 'In Bearbeitung', 'Wird zurzeit durch einen Formularmanager bearbeitet.'),
(4, 'Erledigt', 'Vollständig bearbeitete und abgeschlossene Formulareinträge.');
