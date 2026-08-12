-- Candela RMS - Lifetime activation for THIS machine (fingerprint-bound)
-- Run against the Candela database AFTER registering with CandelaKey-ThisPC.txt
-- (registration writes CANDELA_ID/CANDELA_ID1/CANDELA_ID2/CANDELA_ID3 itself).

-- Maintenance/licence expiry = 9999-12-31 (max SQL datetime; effectively lifetime)
UPDATE tblRCMSConfiguration
SET config_value = '553E061F5F3219B442BB0E5CDFCEEA62'
WHERE config_name = 'CandelaLED';

-- Mark installation as full (non-trial) build
UPDATE tblRCMSConfiguration
SET config_value = '2939F1166AD1C7B2C0A1A1870E5DA5B8'
WHERE config_name = 'Version';
