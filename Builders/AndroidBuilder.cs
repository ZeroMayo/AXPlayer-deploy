// Copyright (c) 2026 ZeroMayo <boomboxrapsody@gmail.com>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AXPlayer.Desktop.Deploy.Uploaders;

namespace AXPlayer.Desktop.Deploy.Builders
{
    public class AndroidBuilder : Builder
    {
        private readonly string? codeSigningPassword;

        public AndroidBuilder(string version, string? codeSigningPassword)
            : base(version)
        {
            if (!string.IsNullOrEmpty(Program.AndroidCodeSigningCertPath))
                this.codeSigningPassword = codeSigningPassword ?? Program.ReadLineMasked("Enter code signing password: ");
        }

        protected override string TargetFramework => "net10.0-android";
        protected override string RuntimeIdentifier => "android-arm64";

        public override Uploader CreateUploader() => new GitHubUploader();

        public override void Build()
        {
            string codeSigningArguments = string.Empty;

            if (!string.IsNullOrEmpty(Program.AndroidCodeSigningCertPath))
            {
                codeSigningArguments +=
                    $" -p:AndroidKeyStore=true"
                    + $" -p:AndroidSigningKeyStore={Program.AndroidCodeSigningCertPath}"
                    + $" -p:AndroidSigningKeyAlias={Path.GetFileNameWithoutExtension(Program.AndroidCodeSigningCertPath)}"
                    + $" -p:AndroidSigningKeyPass={codeSigningPassword}"
                    + $" -p:AndroidSigningStorePass={codeSigningPassword}";
            }

            string[] versionParts = Version.Split('-').First().Split('.');
            string versionCode = versionParts[0].PadLeft(2, '0') + versionParts[1].PadLeft(1, '0') + versionParts[2].PadLeft(1, '0');

            RunDotnetPublish($"-p:ApplicationVersion={versionCode} {codeSigningArguments}");

            File.Move(Path.Combine(Program.StagingPath, "io.zeromayo.axplayer-Signed.apk"), Path.Combine(Program.ReleasesPath, "io.zeromayo.axplayer.apk"), true);
        }
    }
}
