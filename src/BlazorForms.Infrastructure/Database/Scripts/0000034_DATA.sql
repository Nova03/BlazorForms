INSERT INTO form_status (status_id, requires_approval, is_completed, sort_order) VALUES
(1, 0, 0, 1),
(2, 1, 0, 2),
(3, 0, 0, 3),
(4, 0, 1, 4);

INSERT INTO form_status_description (status_id, name, description) VALUES
(1, 'Open', 'New and unprocessed form entries.'),
(2, 'Waiting for approval', 'Form entries that currently need to be approved.'),
(3, 'In process', 'Currently being processed by a form manager.'),
(4, 'Completed', 'Fully processed and completed form entries.'),
(1, 'Offen', 'Neue und unbearbeitete Formulareinträge.'),
(2, 'Warten auf Freigabe', 'Formulareinträge die derzeit noch freigegeben werden müssen.'),
(3, 'In Bearbeitung', 'Wird zurzeit durch einen Formularmanager bearbeitet.'),
(4, 'Erledigt', 'Vollständig bearbeitete und abgeschlossene Formulareinträge.');
