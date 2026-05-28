using CyberGuardAssistant.Models;

namespace CyberGuardAssistant.Services
{
    // ResponseEngine processes what the user types and returns the right response.
    // Part 1 logic is kept intact. Part 2 adds:
    //   - Random responses (multiple tips per topic)
    //   - Sentiment detection (worried / frustrated / curious)
    //   - Memory use (personalise responses using UserProfile)
    //   - Conversation flow (follow-up phrases like "tell me more")
    public class ResponseEngine
    {
        // --- Carried over from Part 1 ---
        private readonly Dictionary<string, Func<string>> _responseMap;
        private readonly List<SecurityTopic> _topicCatalog;

        // --- Part 2 additions ---
        private readonly Random _rand = new Random();
        private string _lastTopic = "";           // tracks last topic for follow-ups
        private UserProfile? _currentUser;        // reference to user memory

        public ResponseEngine()
        {
            _responseMap = InitializeResponses();
            _topicCatalog = BuildTopicCatalog();
        }

        // Call this after creating the engine so it can personalise responses
        public void SetUser(UserProfile user)
        {
            _currentUser = user;
        }

        // ----------------------------------------------------------------
        // Part 1 method — response map (kept, with random lists added)
        // ----------------------------------------------------------------
        private Dictionary<string, Func<string>> InitializeResponses()
        {
            return new Dictionary<string, Func<string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["fundamentals"]          = () => GetCyberSecurityBasics(),
                ["basics"]                = () => GetCyberSecurityBasics(),
                ["what is cybersecurity"] = () => GetCyberSecurityBasics(),

                ["links"]           = () => AnalyzeSuspiciousLinks(),
                ["suspicious links"]= () => AnalyzeSuspiciousLinks(),
                ["bad links"]       = () => AnalyzeSuspiciousLinks(),

                ["phishing"]        = () => DetectPhishingAttempts(),
                ["emails"]          = () => DetectPhishingAttempts(),
                ["phishing emails"] = () => DetectPhishingAttempts(),

                ["prevent"]    = () => PreventionStrategies(),
                ["prevention"] = () => PreventionStrategies(),
                ["protect"]    = () => PreventionStrategies(),

                ["report"]    = () => ReportingProcedures(),
                ["reporting"] = () => ReportingProcedures(),

                ["password"]  = () => GetRandomPasswordTip(),
                ["scam"]      = () => GetRandomScamTip(),
                ["privacy"]   = () => GetRandomPrivacyTip(),
                ["malware"]   = () => GetRandomMalwareTip(),
                ["2fa"]       = () => GetTwoFactorTip(),
                ["firewall"]  = () => GetFirewallTip(),

                ["help"]     = () => ShowAvailableCommands(),
                ["commands"] = () => ShowAvailableCommands(),
                ["menu"]     = () => ShowAvailableCommands(),

                ["about"] = () => GetSystemInfo(),
                ["info"]  = () => GetSystemInfo()
            };
        }

        // ----------------------------------------------------------------
        // Part 1 method — topic catalog (kept exactly)
        // ----------------------------------------------------------------
        private List<SecurityTopic> BuildTopicCatalog()
        {
            return new List<SecurityTopic>
            {
                new SecurityTopic("security",  SecurityCategory.Fundamentals,
                    new[] { "protection", "defense", "safety" }),
                new SecurityTopic("phishing",  SecurityCategory.ThreatDetection,
                    new[] { "fraud", "scam", "deception", "email" }),
                new SecurityTopic("malware",   SecurityCategory.ThreatDetection,
                    new[] { "virus", "trojan", "ransomware" }),
                new SecurityTopic("password",  SecurityCategory.Prevention,
                    new[] { "passphrase", "credentials", "login" }),
                new SecurityTopic("privacy",   SecurityCategory.Prevention,
                    new[] { "personal data", "information", "vpn" }),
                new SecurityTopic("firewall",  SecurityCategory.Prevention,
                    new[] { "network", "block", "traffic" })
            };
        }

        // ----------------------------------------------------------------
        // Part 1 method — main query processor (extended for Part 2)
        // ----------------------------------------------------------------
        public string ProcessUserQuery(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return "I did not catch that. Could you rephrase?";

            var trimmed = query.Trim();
            var lower   = trimmed.ToLower();

            // --- Part 2: handle name introduction ---
            if (lower.Contains("my name is"))
            {
                string name = ExtractAfterPhrase(lower, "my name is");
                if (!string.IsNullOrEmpty(name) && _currentUser != null)
                {
                    _currentUser.Username = CapFirst(name);
                    return $"Nice to meet you, {_currentUser.Username}! " +
                           "I will remember your name throughout our conversation.";
                }
            }

            // --- Part 2: handle favourite topic memory ---
            if (lower.Contains("interested in") || lower.Contains("i like"))
            {
                string phrase = lower.Contains("interested in") ? "interested in" : "i like";
                string topic  = ExtractAfterPhrase(lower, phrase);
                if (!string.IsNullOrEmpty(topic) && _currentUser != null)
                {
                    _currentUser.FavouriteTopic = topic;
                    return $"Great! I will remember that you are interested in {topic}. " +
                           "It is a really important part of staying safe online.";
                }
            }

            // --- Part 2: handle follow-up conversation ---
            if (IsFollowUp(lower))
            {
                if (!string.IsNullOrEmpty(_lastTopic))
                    return DetectSentimentPrefix(lower) + RouteByKeyword(_lastTopic);
                else
                    return "Sure! What topic would you like more on? " +
                           "Try typing 'phishing', 'password', or 'scam'.";
            }

            // --- Part 1: exact match in response map ---
            if (_responseMap.TryGetValue(trimmed, out var responseFunc))
            {
                _lastTopic = trimmed;
                return DetectSentimentPrefix(lower) + responseFunc() + PersonalisedSuffix();
            }

            // --- Part 1: partial keyword matching via topic catalog ---
            var cleaned = SanitizeInput(query);
            foreach (var topic in _topicCatalog)
            {
                if (cleaned.Contains(topic.Keyword) ||
                    topic.RelatedTerms.Any(term => cleaned.Contains(term)))
                {
                    _lastTopic = topic.Keyword;
                    return DetectSentimentPrefix(lower) +
                           RouteByCategory(topic.Category) +
                           PersonalisedSuffix();
                }
            }

            // --- Check response map keys as partial matches ---
            foreach (var key in _responseMap.Keys)
            {
                if (cleaned.Contains(key.ToLower()))
                {
                    _lastTopic = key;
                    return DetectSentimentPrefix(lower) +
                           _responseMap[key]() +
                           PersonalisedSuffix();
                }
            }

            // --- Part 1: contextual fallback ---
            _lastTopic = "";
            return DetectSentimentPrefix(lower) + GenerateContextualResponse(cleaned);
        }

        // ----------------------------------------------------------------
        // Part 1 helper — cleans up user input for matching
        // ----------------------------------------------------------------
        private string SanitizeInput(string input)
        {
            return new string(input
                .Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c))
                .ToArray()).ToLower();
        }

        // ----------------------------------------------------------------
        // Part 1 method — route to response by category
        // ----------------------------------------------------------------
        private string RouteByCategory(SecurityCategory category)
        {
            return category switch
            {
                SecurityCategory.Fundamentals      => GetCyberSecurityBasics(),
                SecurityCategory.ThreatDetection   => DetectPhishingAttempts(),
                SecurityCategory.Prevention        => PreventionStrategies(),
                SecurityCategory.IncidentResponse  => ReportingProcedures(),
                _                                  => GenerateContextualResponse("general")
            };
        }

        // ----------------------------------------------------------------
        // Route by plain keyword string (Part 2 helper for follow-ups)
        // ----------------------------------------------------------------
        private string RouteByKeyword(string keyword)
        {
            return keyword.ToLower() switch
            {
                "password"  => GetRandomPasswordTip(),
                "phishing"  => DetectPhishingAttempts(),
                "scam"      => GetRandomScamTip(),
                "privacy"   => GetRandomPrivacyTip(),
                "malware"   => GetRandomMalwareTip(),
                "2fa"       => GetTwoFactorTip(),
                "firewall"  => GetFirewallTip(),
                "links"     => AnalyzeSuspiciousLinks(),
                "prevent"   => PreventionStrategies(),
                "report"    => ReportingProcedures(),
                _           => RouteByCategory(SecurityCategory.Fundamentals)
            };
        }

        // ================================================================
        // PART 2 — SENTIMENT DETECTION
        // Detects if the user sounds worried, frustrated, or curious
        // and adds an empathetic opener before the response
        // ================================================================
        private string DetectSentimentPrefix(string input)
        {
            string[] worriedWords    = { "worried", "scared", "nervous", "afraid", "anxious" };
            string[] frustratedWords = { "frustrated", "confused", "annoyed", "lost", "angry" };
            string[] curiousWords    = { "curious", "wonder", "interested", "want to know" };

            if (worriedWords.Any(w => input.Contains(w)))
                return "It is completely understandable to feel that way. " +
                       "Cyber threats can feel overwhelming, but you are already taking the right step by learning.\n\n";

            if (frustratedWords.Any(w => input.Contains(w)))
                return "I hear you — let me try to make this as clear as possible for you.\n\n";

            if (curiousWords.Any(w => input.Contains(w)))
                return "Great question! Staying curious is the first step to staying safe.\n\n";

            return "";
        }

        // ================================================================
        // PART 2 — FOLLOW-UP DETECTION
        // Checks if the user wants more on the current topic
        // ================================================================
        private bool IsFollowUp(string input)
        {
            string[] phrases =
            {
                "give me another tip", "tell me more", "explain more",
                "more info", "another tip", "go on", "continue", "what else",
                "keep going", "more please"
            };
            return phrases.Any(p => input.Contains(p));
        }

        // ================================================================
        // PART 2 — PERSONALISED SUFFIX
        // Adds a personal touch if we know the user's name or topic
        // ================================================================
        private string PersonalisedSuffix()
        {
            if (_currentUser == null) return "";

            string suffix = "";

            if (!string.IsNullOrEmpty(_currentUser.FavouriteTopic))
                suffix += $"\n\nAs someone interested in {_currentUser.FavouriteTopic}, " +
                          "you may also want to review your account security settings regularly.";

            if (_currentUser.Username != "Guest")
                suffix += $"\n\nI hope that helps, {_currentUser.Username}!";

            return suffix;
        }

        // ================================================================
        // PART 2 — RANDOM RESPONSE LISTS
        // Using List<string> and Random to pick a different tip each time
        // ================================================================

        private string GetRandomPasswordTip()
        {
            var tips = new List<string>
            {
                "🔑 Use at least 12 characters mixing uppercase, lowercase, numbers, and symbols. " +
                "The longer the password, the harder it is to crack.",

                "🔑 Never reuse the same password on different sites. " +
                "If one site is breached, attackers will try that password everywhere else.",

                "🔑 Consider using a password manager like Bitwarden or KeePassXC. " +
                "It remembers all your passwords so you only need to remember one master password.",

                "🔑 Avoid using your name, birthday, or pet's name. " +
                "Hackers try these first because people use them so often."
            };
            return tips[_rand.Next(tips.Count)];
        }

        private string GetRandomScamTip()
        {
            var tips = new List<string>
            {
                "💰 If an offer sounds too good to be true, it almost certainly is. " +
                "Scammers rely on urgency and excitement to make you act before you think.",

                "💰 Never send money or gift cards to someone you have only spoken to online. " +
                "This is one of the most common scam tactics.",

                "💰 Be suspicious of unexpected prizes, lottery wins, or job offers that arrive out of nowhere.",

                "💰 Always verify by contacting the company directly using a number from their official website, " +
                "not from the suspicious message itself."
            };
            return tips[_rand.Next(tips.Count)];
        }

        private string GetRandomPrivacyTip()
        {
            var tips = new List<string>
            {
                "🔒 Check your social media privacy settings. Limit who can see your posts, friends list, and contact info.",

                "🔒 Use a VPN on public Wi-Fi. Without one, anyone on the same network could potentially intercept your data.",

                "🔒 Think before you post. Once personal information is online, it is very difficult to fully remove.",

                "🔒 Review app permissions on your phone. Many apps request access to your camera, microphone, or location " +
                "when they do not actually need it."
            };
            return tips[_rand.Next(tips.Count)];
        }

        private string GetRandomMalwareTip()
        {
            var tips = new List<string>
            {
                "🦠 Keep your operating system and software updated. Many updates patch security holes that malware exploits.",

                "🦠 Only download software from official, trusted sources. Pirated software is a common way malware is spread.",

                "🦠 Run a reputable antivirus with real-time scanning enabled. " +
                "Free options like Windows Defender are better than no protection at all.",

                "🦠 Be careful with USB drives. Plugging in an unknown USB can automatically install malware."
            };
            return tips[_rand.Next(tips.Count)];
        }

        private string GetTwoFactorTip()
        {
            return "📱 Two-Factor Authentication (2FA) adds a second step to logging in. " +
                   "Even if someone steals your password, they still cannot access your account without the second factor.\n\n" +
                   "Enable it on email, banking, and social media first — those are the highest-value targets.\n\n" +
                   "Use an authenticator app (like Google Authenticator) rather than SMS when possible. " +
                   "SMS codes can be intercepted through SIM-swapping attacks.";
        }

        private string GetFirewallTip()
        {
            return "🛡️ A firewall monitors incoming and outgoing network traffic and blocks suspicious connections.\n\n" +
                   "Make sure your operating system's built-in firewall is switched on — " +
                   "Windows and macOS both have one.\n\n" +
                   "A firewall works best as part of a layered defence: " +
                   "combine it with antivirus software and safe browsing habits.";
        }

        // ================================================================
        // PART 1 RESPONSE METHODS — kept exactly as written in Part 1
        // ================================================================

        private string GetCyberSecurityBasics()
        {
            return @"🔒 CYBERSECURITY FUNDAMENTALS

Digital protection encompasses three core pillars:

1. CONFIDENTIALITY - Ensuring private data stays private
   • Encryption of sensitive information
   • Access control mechanisms
   • Authentication protocols

2. INTEGRITY - Maintaining data accuracy
   • Hash verification
   • Version control
   • Backup strategies

3. AVAILABILITY - Reliable access to resources
   • Redundant systems
   • DDoS protection
   • Disaster recovery plans

The threat landscape evolves daily. Staying informed is your best defense.";
        }

        private string AnalyzeSuspiciousLinks()
        {
            return @"🔗 LINK VERIFICATION PROTOCOL

Before clicking any URL, perform these checks:

✓ HOVER TEST: Float your mouse over the link (don't click!)
  - Preview the actual destination in your browser's corner

✓ SPELLING AUDIT: Examine the domain carefully
  - 'amaz0n.com' vs 'amazon.com'
  - Extra hyphens or dots: 'secure-bank-login.com'

✓ SSL CERTIFICATE: Look for the padlock icon
  - BUT remember: HTTPS doesn't guarantee legitimacy

✓ SHORT URL CAUTION: TinyURL, bit.ly links
  - Use expanders like checkshorturl.com first

RED FLAGS:
• Urgency tactics ('Account expires in 1 hour!')
• Grammatical errors in professional communications
• Requests for credentials via email";
        }

        private string DetectPhishingAttempts()
        {
            return @"📧 EMAIL THREAT ANALYSIS

Phishing indicators fall into these categories:

SENDER ANOMALIES:
• Display name spoofing: 'Microsoft Support' <hacker@xyz.ru>
• Reply-to mismatches
• Domain typos: 'support@micros0ft.com'

CONTENT WARNINGS:
• Generic greetings ('Dear Customer' vs your actual name)
• Threatening language ('Legal action pending')
• Unexpected attachments (.zip, .exe, .scr files)

TECHNICAL SIGNS:
• Mismatched hyperlink text vs destination
• Embedded images instead of text (to bypass filters)

When uncertain: Contact the organisation directly through their
official website — NOT via email reply.";
        }

        private string PreventionStrategies()
        {
            return @"🛡️ PROACTIVE DEFENSE MEASURES

Layer your security with these practices:

AUTHENTICATION:
• Enable Multi-Factor Authentication (MFA) everywhere
• Use password managers (Bitwarden, KeePassXC)
• Unique passwords per service (never reuse!)

SYSTEM HYGIENE:
• Automatic security updates enabled
• Antimalware with real-time scanning
• Firewall enabled on all networks

BACKUP STRATEGY (3-2-1 Rule):
• 3 copies of important data
• 2 different media types
• 1 offsite/cloud location";
        }

        private string ReportingProcedures()
        {
            return @"📢 INCIDENT REPORTING CHANNELS

IMMEDIATE ACTIONS:
1. Screenshot the evidence (URL, email headers, content)
2. Do NOT interact further (don't click, reply, or download)
3. Disconnect if malware is suspected

REPORTING PATHWAYS:

Phishing Emails:
• Forward to: reportphishing@apwg.org
• Your IT security team

Fraudulent Websites:
• Google Safe Browsing: safebrowsing.google.com
• FBI IC3: ic3.gov (for financial fraud)

Identity Theft:
• FTC IdentityTheft.gov
• Local law enforcement for documentation";
        }

        private string ShowAvailableCommands()
        {
            return @"📋 AVAILABLE COMMANDS

SECURITY BASICS:
• 'fundamentals' or 'basics'   - Core cybersecurity concepts
• 'what is cybersecurity'      - Introduction to digital safety

THREAT IDENTIFICATION:
• 'links' or 'suspicious links' - Verify URL safety
• 'phishing' or 'emails'        - Recognise email scams
• 'scam'                        - Online scam awareness
• 'malware'                     - Malware and virus tips

PROTECTION:
• 'prevent' or 'prevention'     - Defence strategies
• 'password'                    - Password safety tips
• 'privacy'                     - Privacy best practices
• '2fa'                         - Two-factor authentication
• 'firewall'                    - Firewall guidance

RESPONSE:
• 'report' or 'reporting'       - Where to report incidents

SYSTEM:
• 'help' or 'menu'              - Show this command list
• 'about' or 'info'             - System information

TIPS:
• Tell me your name: 'My name is Alex'
• Share your interest: 'I am interested in privacy'
• Ask for more: 'Give me another tip' or 'Tell me more'";
        }

        private string GetSystemInfo()
        {
            return $@"ℹ️ SYSTEM INFORMATION

CyberGuard Assistant v2.1 — Part 2 GUI Edition
Session started: {DateTime.Now:yyyy-MM-dd HH:mm}
Runtime: .NET 6.0 (Windows)

New in Part 2:
  • WinForms graphical interface
  • Sentiment detection
  • Memory and personalisation
  • Random varied responses
  • Conversation flow / follow-ups
  • Voice greeting on startup

Type 'help' to see available topics.";
        }

        private string GenerateContextualResponse(string context)
        {
            var fallbacks = new List<string>
            {
                $"I see you are asking about '{context}'. Try 'help' to see what I can assist with, " +
                "or rephrase using keywords like 'phishing', 'password', or 'privacy'.",

                $"I am not quite sure about '{context}'. Would you like to see available commands? Type 'help'.",

                "I did not recognise that topic. For general cybersecurity guidance, try typing 'fundamentals' or 'phishing'."
            };
            return fallbacks[_rand.Next(fallbacks.Count)];
        }

        // ================================================================
        // HELPERS
        // ================================================================

        private string ExtractAfterPhrase(string input, string phrase)
        {
            int idx = input.IndexOf(phrase);
            if (idx < 0) return "";
            return input.Substring(idx + phrase.Length).Trim().TrimEnd('.', '!', '?', ',');
        }

        private string CapFirst(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            return char.ToUpper(text[0]) + text.Substring(1);
        }
    }
}
