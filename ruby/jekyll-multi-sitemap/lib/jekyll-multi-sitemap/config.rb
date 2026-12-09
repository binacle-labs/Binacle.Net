# frozen_string_literal: true

module Jekyll
  module MultiSitemap
    MODES = %w[opt-in opt-out].freeze

    class Config
      attr_reader :path, :index, :mode, :files

      def self.from(site)
        raw = site.config['sitemaps']
        return nil unless raw.is_a?(Hash)

        new(raw)
      end

      def initialize(raw)
        @path = raw['path'].nil? ? '/' : raw['path'].to_s
        @index = raw['index']&.to_s
        @mode = build_mode(raw['mode'])
        @files = build_files(raw['files'])
        @raw = raw
      end

      def index_dir
        File.dirname(@index)
      end

      def index_name
        File.basename(@index)
      end

      def index_path
        Urls.leading_slash(@index)
      end

      # Liquid reads this back as site.sitemaps.urls.
      def publish_urls(urls)
        @raw['urls'] = urls
      end

      private

      def build_mode(value)
        mode = value.nil? ? 'opt-in' : value.to_s
        raise Error, "sitemaps mode must be one of #{MODES.join(', ')}: #{mode.inspect}" unless MODES.include?(mode)

        mode
      end

      # No files key at all is a site that only uses the tags.
      def build_files(files)
        return [] if files.nil?
        raise Error, 'sitemaps files must be a non-empty list' unless files.is_a?(Array) && !files.empty?

        files.map { |file| FileConfig.new(file, @path) }
      end
    end
  end
end
